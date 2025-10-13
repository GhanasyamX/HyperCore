using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Default analytics implementation that fans out flat events to configured destinations
    /// while automatically enriching payloads with shared contextual data.
    /// </summary>
    public class AnalyticsService : IAnalytics
    {
        private static readonly Type[] AllowedNumericTypes =
        {
            typeof(byte), typeof(sbyte), typeof(short), typeof(ushort),
            typeof(int), typeof(uint), typeof(long), typeof(ulong),
            typeof(float), typeof(double), typeof(decimal)
        };

        private  List<IAnalyticsDestination> _destinations;
        private readonly List<IAnalyticsContextProvider> _contextProviders;
        private readonly bool _hasContextProviders;

        public AnalyticsService(IEnumerable<IAnalyticsDestination> destinations, IEnumerable<IAnalyticsContextProvider> contextProviders = null)
        {
            if (destinations == null)
            {
                throw new ArgumentNullException(nameof(destinations));
            }

            _destinations = destinations.Where(d => d != null).ToList();
            _contextProviders = contextProviders?.Where(p => p != null).ToList() ?? new List<IAnalyticsContextProvider>();
            _hasContextProviders = _contextProviders.Count > 0;

            if (_destinations.Count == 0)
            {
                Debug.LogWarning("[Analytics] No destinations configured. Events will be ignored.");
            }
        }

            public void AddDestination(IAnalyticsDestination destination)
            {
                if (destination == null)
                {
                    _destinations=new List<IAnalyticsDestination>();
                }

                if (!_destinations.Contains(destination))
                {
                    _destinations.Add(destination);
                }
        }

        public void SendEvent(string eventName, IReadOnlyDictionary<string, object> properties = null)
        {
            if (string.IsNullOrWhiteSpace(eventName))
            {
                Debug.LogWarning("[Analytics] Attempted to send an event without a name.");
                return;
            }

            var mergedProperties = _hasContextProviders
                ? MergeWithContext(properties)
                : CopyIfNeeded(properties);

            var analyticsEvent = new AnalyticsEvent(eventName, mergedProperties);
            Dispatch(analyticsEvent);
        }

        private IReadOnlyDictionary<string, object> MergeWithContext(IReadOnlyDictionary<string, object> properties)
        {
            var merged = new Dictionary<string, object>(StringComparer.Ordinal);

            foreach (var provider in _contextProviders)
            {
                AppendProperties(provider.GetContext(), merged, overwrite: false);
            }

            AppendProperties(properties, merged, overwrite: true);

            return merged;
        }

        private IReadOnlyDictionary<string, object> CopyIfNeeded(IReadOnlyDictionary<string, object> properties)
        {
            if (properties == null || properties.Count == 0)
            {
                return null;
            }

            // Validate but avoid allocations when possible.
            if (ArePropertiesValid(properties))
            {
                return properties;
            }

            var copy = new Dictionary<string, object>(properties.Count, StringComparer.Ordinal);
            AppendProperties(properties, copy, overwrite: true);
            return copy;
        }

        private void Dispatch(AnalyticsEvent analyticsEvent)
        {
            if (_destinations.Count == 0)
            {
                return;
            }

            foreach (var destination in _destinations)
            {
                try
                {
                    destination.Send(analyticsEvent);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Analytics] Destination {destination.GetType().Name} failed: {ex.Message}");
                }
            }
        }

        private void AppendProperties(IReadOnlyDictionary<string, object> source, IDictionary<string, object> target, bool overwrite)
        {
            if (source == null)
            {
                return;
            }

            foreach (var entry in source)
            {
                if (!IsSupportedValue(entry.Value))
                {
                    Debug.LogWarning($"[Analytics] Skipped unsupported value type '{entry.Value?.GetType().Name}' for key '{entry.Key}'.");
                    continue;
                }

                if (overwrite || !target.ContainsKey(entry.Key))
                {
                    target[entry.Key] = entry.Value;
                }
            }
        }

        private bool ArePropertiesValid(IReadOnlyDictionary<string, object> properties)
        {
            foreach (var entry in properties)
            {
                if (!IsSupportedValue(entry.Value))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsSupportedValue(object value)
        {
            if (value == null)
            {
                return true;
            }

            var type = value.GetType();

            if (type == typeof(string) || type == typeof(bool) || type == typeof(char) ||
                type == typeof(DateTime) || type == typeof(DateTimeOffset))
            {
                return true;
            }

            if (AllowedNumericTypes.Contains(type))
            {
                return true;
            }

            return false;
        }
    }
}
