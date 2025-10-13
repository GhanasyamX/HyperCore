using System.Collections.Generic;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Provides additional flat key/value pairs to be merged into every analytics event.
    /// Used to append session, build, or player metadata without burdening call sites.
    /// </summary>
    public interface IAnalyticsContextProvider
    {
        IReadOnlyDictionary<string, object> GetContext();
    }
}
