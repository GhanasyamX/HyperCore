namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Represents a concrete backend (Firebase, AppsFlyer, GameAnalytics, etc.)
    /// that can receive analytics events.
    /// </summary>
    public interface IAnalyticsDestination
    {
        void Send(AnalyticsEvent analyticsEvent);
    }
}
