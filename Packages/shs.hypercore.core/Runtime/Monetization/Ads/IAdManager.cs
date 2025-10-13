using System;

namespace SHS.HyperCore.Monetization.Ads
{
    public interface IAdManager
    {
        void ShowInterstitialAd(Action onAdClosed = null);
        void ShowRewardedAd(Action onAdWatched);
        bool IsRewardedAdAvailable();
        bool IsInterstitialAdAvailable();
        bool IsAdRemoved();
        void RemoveAds();
    }
}