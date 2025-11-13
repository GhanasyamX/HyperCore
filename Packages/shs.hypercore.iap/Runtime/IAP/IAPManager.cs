using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Central manager that wires IAP modules, store handlers and configuration data together.
    /// </summary>
    public class IAPManager : MonoBehaviour
    {
        public static IAPManager Instance { get; private set; }

        [Header("Catalog Configuration")]
        [SerializeField] private TextAsset productCatalog;
        [SerializeField] private List<IAPRewardEntry> rewardCatalog = new List<IAPRewardEntry>();

        [Header("Dependencies")]
        [SerializeField] private MonoBehaviour iapHandlerBehaviour;

        private readonly HashSet<IAPModuleBase> registeredModules = new HashSet<IAPModuleBase>();
        private readonly Dictionary<string, List<EconomyRewardReference>> rewardLookup = new Dictionary<string, List<EconomyRewardReference>>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, string> productLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private IIAPHandler handler;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            BuildRewardLookup();
            InitializeHandler();
            LoadProductCatalog();
            ReconfigureAllModules();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void InitializeHandler()
        {
            if (iapHandlerBehaviour == null)
            {
                return;
            }

            handler = iapHandlerBehaviour as IIAPHandler;
            if (handler == null)
            {
                Debug.LogError("[IAP] The provided handler behaviour does not implement IIAPHandler.");
            }
        }

        private void LoadProductCatalog()
        {
            if (productCatalog == null)
            {
                Debug.LogWarning("[IAP] Product catalog CSV not configured.");
                productLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                return;
            }

            var parser = new IAPProductCatalogParser();
            try
            {
                productLookup = parser.Parse(productCatalog.text);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[IAP] Failed to parse product catalog: {exception.Message}");
                productLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private void BuildRewardLookup()
        {
            rewardLookup.Clear();
            foreach (var entry in rewardCatalog.Where(e => !string.IsNullOrEmpty(e.IapId)))
            {
                if (!rewardLookup.TryGetValue(entry.IapId, out var rewards))
                {
                    rewards = new List<EconomyRewardReference>();
                    rewardLookup.Add(entry.IapId, rewards);
                }

                rewards.Clear();
                if (entry.Rewards != null)
                {
                    rewards.AddRange(entry.Rewards.Where(r => r != null));
                }
            }

            if (Instance == this)
            {
                ReconfigureAllModules();
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            BuildRewardLookup();
        }
#endif

        internal void RegisterModule(IAPModuleBase module)
        {
            if (module == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(module.IapId))
            {
                Debug.LogWarning($"[IAP] Module '{module.name}' does not have an IAP id configured.");
                return;
            }

            registeredModules.Add(module);
            ConfigureModule(module);
        }

        internal void UnregisterModule(IAPModuleBase module)
        {
            if (module == null)
            {
                return;
            }

            registeredModules.Remove(module);
        }

        private void ConfigureModule(IAPModuleBase module)
        {
            if (!productLookup.TryGetValue(module.IapId, out var productId))
            {
                Debug.LogWarning($"[IAP] No product configured for IAP id '{module.IapId}'.");
                return;
            }

            var productDetails = ResolveProductDetails(productId) ?? new IAPProductDetails(productId);
            var rewards = rewardLookup.TryGetValue(module.IapId, out var rewardList)
                ? (IReadOnlyList<EconomyRewardReference>)new List<EconomyRewardReference>(rewardList)
                : Array.Empty<EconomyRewardReference>();

            var configuration = new IAPModuleConfiguration(module.IapId, productId, productDetails, rewards);
            module.ReceiveConfiguration(configuration);
        }

        private void ReconfigureAllModules()
        {
            foreach (var module in registeredModules.ToList())
            {
                ConfigureModule(module);
            }
        }

        private IAPProductDetails ResolveProductDetails(string productId)
        {
            if (handler is IIAPProductDetailsProvider provider)
            {
                return provider.GetProductDetails(productId);
            }

            return new IAPProductDetails(productId);
        }

        internal void ProcessPurchaseRequest(IAPModuleBase module, Action<bool, string> onPurchaseComplete)
        {
            if (module == null)
            {
                onPurchaseComplete?.Invoke(false, "Module reference missing");
                return;
            }

            if (!productLookup.TryGetValue(module.IapId, out var productId))
            {
                onPurchaseComplete?.Invoke(false, $"No product configured for IAP id '{module.IapId}'.");
                return;
            }

            if (handler == null)
            {
                onPurchaseComplete?.Invoke(false, "IAP handler not configured.");
                return;
            }

            handler.BuyProduct(productId, onPurchaseComplete);
        }
    }

    /// <summary>
    /// Optional interface allowing handlers to expose product metadata to the manager.
    /// </summary>
    public interface IIAPProductDetailsProvider
    {
        IAPProductDetails GetProductDetails(string productId);
    }

    [Serializable]
    public class IAPRewardEntry
    {
        [SerializeField] private string iapId;
        [SerializeField] private List<EconomyRewardReference> rewards = new List<EconomyRewardReference>();

        public string IapId => iapId;
        public List<EconomyRewardReference> Rewards => rewards;
    }
}
