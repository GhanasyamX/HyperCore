#if UNITY_PURCHASING
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Unity IAP backed handler that works with both iOS and Android storefronts through Unity Purchasing.
    /// Attach this to the manager and configure the Unity IAP catalog via Window &gt; Unity IAP &gt; IAP Catalog.
    /// </summary>
    [AddComponentMenu("HyperCore/Monetization/Unity IAP Handler")]
    public class UnityIAPHandler : MonoBehaviour, IIAPHandler, IStoreListener, IIAPProductDetailsProvider
    {
        [Header("Initialization")]
        [SerializeField]
        private bool initializeOnStart = true;

        [Tooltip("Optional extra products to register in addition to the Unity IAP catalog entries.")]
        [SerializeField]
        private List<AdditionalProduct> additionalProducts = new List<AdditionalProduct>();

        private IStoreController storeController;
        private IExtensionProvider extensionProvider;
        private bool initializing;

        private Action<bool, string> pendingPurchaseCallback;
        private Action<bool, string> pendingRestoreCallback;

        private readonly Dictionary<string, IAPProductDetails> productDetailsCache =
            new Dictionary<string, IAPProductDetails>(StringComparer.OrdinalIgnoreCase);

        private bool IsInitialized => storeController != null && extensionProvider != null;

        private void Start()
        {
            if (initializeOnStart)
            {
                InitializePurchasing();
            }
        }

        /// <summary>
        /// Explicitly kicks off Unity Purchasing initialisation if automatic initialisation is disabled.
        /// </summary>
        public void InitializePurchasing()
        {
            if (IsInitialized || initializing)
            {
                return;
            }

            var module = StandardPurchasingModule.Instance(AppStore.NotSpecified);
            var builder = ConfigurationBuilder.Instance(module);

            var catalog = ProductCatalog.LoadDefaultCatalog();
            if (catalog != null && catalog.allProducts.Count > 0)
            {
                IAPConfigurationHelper.PopulateConfigurationBuilder(ref builder, catalog);
            }
            else
            {
                Debug.LogWarning("[IAP] Unity IAP catalog is empty. Configure it via Window > Unity IAP > IAP Catalog.");
            }

            foreach (var product in additionalProducts)
            {
                if (!string.IsNullOrEmpty(product.ProductId))
                {
                    builder.AddProduct(product.ProductId, product.ProductType);
                }
            }

            initializing = true;
            UnityPurchasing.Initialize(this, builder);
        }

        public void BuyProduct(string productId, Action<bool, string> onPurchaseComplete)
        {
            if (!IsInitialized)
            {
                onPurchaseComplete?.Invoke(false, "Unity Purchasing is not initialised yet.");
                if (!initializing)
                {
                    InitializePurchasing();
                }
                return;
            }

            var product = storeController.products.WithID(productId);
            if (product == null)
            {
                onPurchaseComplete?.Invoke(false, $"Product '{productId}' is not available in the Unity IAP catalog.");
                return;
            }

            if (pendingPurchaseCallback != null)
            {
                onPurchaseComplete?.Invoke(false, "Another purchase is already in progress.");
                return;
            }

            pendingPurchaseCallback = onPurchaseComplete;
            storeController.InitiatePurchase(product);
        }

        public void RestorePurchases(Action<bool, string> onRestoreComplete)
        {
            if (!IsInitialized)
            {
                onRestoreComplete?.Invoke(false, "Unity Purchasing is not initialised yet.");
                return;
            }

            try
            {
                pendingRestoreCallback = onRestoreComplete;

                var appleExtensions = extensionProvider.GetExtension<IAppleExtensions>();
                if (appleExtensions != null)
                {
                    appleExtensions.RestoreTransactions(result =>
                    {
                        pendingRestoreCallback?.Invoke(result, result ? string.Empty : "Restore failed");
                        pendingRestoreCallback = null;
                    });
                    return;
                }

                var googleExtensions = extensionProvider.GetExtension<IGooglePlayStoreExtensions>();
                if (googleExtensions != null)
                {
                    googleExtensions.RestoreTransactions(result =>
                    {
                        pendingRestoreCallback?.Invoke(result, result ? string.Empty : "Restore failed");
                        pendingRestoreCallback = null;
                    });
                    return;
                }

                onRestoreComplete?.Invoke(false, "Restore purchases is not supported on this platform.");
                pendingRestoreCallback = null;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[IAP] Restore failed: {exception.Message}");
                onRestoreComplete?.Invoke(false, exception.Message);
                pendingRestoreCallback = null;
            }
        }

        public bool IsProductPurchased(string productId)
        {
            if (!IsInitialized)
            {
                return false;
            }

            var product = storeController.products.WithID(productId);
            return product != null && product.hasReceipt;
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            initializing = false;
            storeController = controller;
            extensionProvider = extensions;
            CacheProductDetails();
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            initializing = false;
            Debug.LogError($"[IAP] Unity Purchasing failed to initialise: {error}");
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            initializing = false;
            Debug.LogError($"[IAP] Unity Purchasing failed to initialise: {error} - {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            CacheProductDetails();
            pendingPurchaseCallback?.Invoke(true, string.Empty);
            pendingPurchaseCallback = null;
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            var message = $"Purchase of '{product?.definition?.id}' failed: {failureReason}";
            Debug.LogWarning($"[IAP] {message}");
            pendingPurchaseCallback?.Invoke(false, message);
            pendingPurchaseCallback = null;
        }

        public IAPProductDetails GetProductDetails(string productId)
        {
            if (productDetailsCache.TryGetValue(productId, out var details))
            {
                return details;
            }

            if (storeController == null)
            {
                return null;
            }

            var product = storeController.products.WithID(productId);
            if (product == null)
            {
                return null;
            }

            details = CreateDetails(product);
            productDetailsCache[productId] = details;
            return details;
        }

        private void CacheProductDetails()
        {
            if (storeController == null)
            {
                return;
            }

            foreach (var product in storeController.products.all)
            {
                if (product == null)
                {
                    continue;
                }

                productDetailsCache[product.definition.id] = CreateDetails(product);
            }
        }

        private static IAPProductDetails CreateDetails(Product product)
        {
            var metadata = product.metadata;
            return new IAPProductDetails(
                product.definition.id,
                metadata?.localizedTitle ?? string.Empty,
                metadata?.localizedDescription ?? string.Empty,
                metadata?.localizedPriceString ?? string.Empty,
                metadata?.isoCurrencyCode ?? string.Empty,
                metadata != null ? (decimal)metadata.localizedPrice : 0m);
        }

        [Serializable]
        private class AdditionalProduct
        {
            [SerializeField]
            private string productId;

            [SerializeField]
            private ProductType productType = ProductType.Consumable;

            public string ProductId => productId;
            public ProductType ProductType => productType;
        }
    }
}
#else
using System;
using UnityEngine;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Placeholder handler used when Unity Purchasing is not installed in the project.
    /// </summary>
    [AddComponentMenu("HyperCore/Monetization/Unity IAP Handler (Disabled)")]
    public class UnityIAPHandler : MonoBehaviour, IIAPHandler
    {
        public void BuyProduct(string productId, Action<bool, string> onPurchaseComplete)
        {
            Debug.LogError("Unity Purchasing package is not installed. Cannot process purchases.");
            onPurchaseComplete?.Invoke(false, "Unity Purchasing is not available.");
        }

        public void RestorePurchases(Action<bool, string> onRestoreComplete)
        {
            Debug.LogError("Unity Purchasing package is not installed. Cannot restore purchases.");
            onRestoreComplete?.Invoke(false, "Unity Purchasing is not available.");
        }

        public bool IsProductPurchased(string productId)
        {
            Debug.LogError("Unity Purchasing package is not installed. Cannot query purchases.");
            return false;
        }
    }
}
#endif
