using System.Collections.Generic;
using System.Text;
using SHS.HyperCore.Analytics;
using UnityEngine;

/// <summary>
/// Simple analytics destination used in the demo scene to display events in the console
/// and optionally keep them buffered for inspection.
/// </summary>
public class DemoAnalyticsEndpoint : MonoBehaviour, IAnalyticsDestination
{
    [SerializeField] private bool logToConsole = true;
    [SerializeField] private bool keepHistory;

    private readonly List<AnalyticsEvent> history = new();

    public IReadOnlyList<AnalyticsEvent> History => history;

    public void Send(AnalyticsEvent analyticsEvent)
    {
        if (keepHistory)
        {
            history.Add(analyticsEvent);
        }

        if (logToConsole)
        {
            Debug.Log(FormatMessage(analyticsEvent));
        }
    }

    private string FormatMessage(AnalyticsEvent analyticsEvent)
    {
        var builder = new StringBuilder();
        builder.Append("[DemoAnalytics] ")
            .Append(analyticsEvent.Name)
            .Append(" @ ")
            .Append(analyticsEvent.Timestamp.ToString("HH:mm:ss"));

        var properties = analyticsEvent.Properties;
        if (properties != null && properties.Count > 0)
        {
            builder.Append(" { ");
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

            builder.Append(" }");
        }

        return builder.ToString();
    }

    public void ClearHistory()
    {
        history.Clear();
    }
}
