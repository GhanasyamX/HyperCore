using System;
using System.Collections.Generic;
using SHS.HyperCore.Economy;
using UnityEngine;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Configuration payload shared with individual IAP modules once the manager resolves their mapping.
    /// </summary>
    public class IAPModuleConfiguration
    {
        public string IapId { get; }
        public string ProductId { get; }
        public IAPProductDetails ProductDetails { get; }
        public IReadOnlyList<EconomyRewardReference> Rewards { get; }

        public IAPModuleConfiguration(
            string iapId,
            string productId,
            IAPProductDetails productDetails,
            IReadOnlyList<EconomyRewardReference> rewards)
        {
            IapId = iapId;
            ProductId = productId;
            ProductDetails = productDetails;
            Rewards = rewards ?? Array.Empty<EconomyRewardReference>();
        }
    }

    /// <summary>
    /// Lightweight wrapper for product information.
    /// </summary>
    public class IAPProductDetails
    {
        public string ProductId { get; }
        public string Title { get; }
        public string Description { get; }
        public string LocalizedPriceString { get; }
        public string IsoCurrencyCode { get; }
        public decimal LocalizedPrice { get; }

        public IAPProductDetails(
            string productId,
            string title = "",
            string description = "",
            string localizedPriceString = "",
            string isoCurrencyCode = "",
            decimal localizedPrice = 0m)
        {
            ProductId = productId;
            Title = title;
            Description = description;
            LocalizedPriceString = localizedPriceString;
            IsoCurrencyCode = isoCurrencyCode;
            LocalizedPrice = localizedPrice;
        }
    }

    /// <summary>
    /// Serializable description of a reward granted by purchasing a module product.
    /// The concrete economy item type is resolved later using the provided resolver to keep things generic.
    /// </summary>
    [Serializable]
    public class EconomyRewardReference
    {
        [SerializeField]
        private string economyItemId;

        [SerializeField]
        private long amount = 1;

        public string EconomyItemId => economyItemId;
        public long Amount => amount;

        public EconomyRewardReference()
        {
        }

        public EconomyRewardReference(string economyItemId, long amount)
        {
            this.economyItemId = economyItemId;
            this.amount = amount;
        }

        public void GrantTo<T>(GameEconomy<T> economy, Func<string, T> itemResolver) where T : Enum
        {
            if (economy == null)
            {
                throw new ArgumentNullException(nameof(economy));
            }

            if (itemResolver == null)
            {
                throw new ArgumentNullException(nameof(itemResolver));
            }

            var item = itemResolver(EconomyItemId);
            economy.AddItems(item, Amount);
        }
    }
}
