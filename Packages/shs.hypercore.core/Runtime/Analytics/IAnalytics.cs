using System.Collections.Generic;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Minimal analytics surface used to emit lightweight events to one or more backends.
    /// Designed for hyper-casual style projects where only flat key/value payloads are required.
    /// </summary>
    public interface IAnalytics
    {
        /// <summary>
        /// Sends an analytics event using an optional flat payload of primitive values.
        /// </summary>
        /// <param name="eventName">Unique identifier for the event (e.g. "level_started").</param>
        /// <param name="properties">
        /// Optional set of context values. All values should be primitives (string, int, float, double, bool, long).
        /// </param>
        void SendEvent(string eventName, IReadOnlyDictionary<string, object> properties = null);
    }
}
