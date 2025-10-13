using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Simple destination that logs analytics events to the Unity console.
    /// Helpful during development when no backend is wired in yet.
    /// </summary>
    public class DebugAnalyticsDestination : IAnalyticsDestination
    {
        public bool Enabled { get; set; } = true;

        public void Send(AnalyticsEvent analyticsEvent)
        {
            if (!Enabled)
            {
                return;
            }

            var builder = new StringBuilder();
            builder.Append("[Analytics] ").Append(analyticsEvent.Name);

            var properties = analyticsEvent.Properties;
            if (properties != null && properties.Count > 0)
            {
                builder.Append(" { ");
                AppendProperties(builder, properties);
                builder.Append(" }");
            }

            Debug.Log(builder.ToString());
        }

        private void AppendProperties(StringBuilder builder, IReadOnlyDictionary<string, object> properties)
        {
            var index = 0;
            foreach (var property in properties)
            {
                if (index > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(property.Key).Append(": ").Append(property.Value);
                index++;
            }
        }
    }
}
