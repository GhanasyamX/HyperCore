namespace SHS.HyperCore.Monetization.IAP
{
    public interface IIAPHandler
    {
        void BuyProduct(string productId, System.Action<bool, string> onPurchaseComplete);
        void RestorePurchases(System.Action<bool, string> onRestoreComplete);
        bool IsProductPurchased(string productId);
    }
}
