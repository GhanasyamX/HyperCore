using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Immutable struct that represents a single analytics event with a flat payload.
    /// </summary>
    public readonly struct AnalyticsEvent
    {
        private static readonly IReadOnlyDictionary<string, object> NoProperties =
            new ReadOnlyDictionary<string, object>(new Dictionary<string, object>());

        public string Name { get; }
        public DateTimeOffset Timestamp { get; }
        public IReadOnlyDictionary<string, object> Properties { get; }

        public AnalyticsEvent(string name, IReadOnlyDictionary<string, object> properties = null)
            : this(name, DateTimeOffset.UtcNow, properties)
        {
        }

        public AnalyticsEvent(string name, DateTimeOffset timestamp, IReadOnlyDictionary<string, object> properties)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Event name must be provided.", nameof(name));
            }

            Name = name;
            Timestamp = timestamp;
            Properties = properties ?? NoProperties;
        }
    }
}
