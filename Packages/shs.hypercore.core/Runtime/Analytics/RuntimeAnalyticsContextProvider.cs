using System;
using System.Collections.Generic;
using UnityEngine;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// Lightweight context provider that tracks session and player metadata and
    /// exposes basic device/game information.
    /// </summary>
    public class RuntimeAnalyticsContextProvider : IAnalyticsContextProvider
    {
        private readonly Dictionary<string, object> _context = new Dictionary<string, object>(StringComparer.Ordinal);

        public RuntimeAnalyticsContextProvider()
        {
            _context["app_version"] = Application.version;
            _context["platform"] = Application.platform.ToString();
            _context["device_language"] = Application.systemLanguage.ToString();
        }

        public void SetPlayerId(string playerId)
        {
            UpdateOrRemove("player_id", playerId);
        }

        public void SetSessionId(string sessionId)
        {
            UpdateOrRemove("session_id", sessionId);
        }

        public void SetBuildLabel(string buildLabel)
        {
            UpdateOrRemove("build_label", buildLabel);
        }

        public IReadOnlyDictionary<string, object> GetContext()
        {
            return _context;
        }

        private void UpdateOrRemove(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (_context.ContainsKey(key))
                {
                    _context.Remove(key);
                }
            }
            else
            {
                _context[key] = value;
            }
        }
    }
}
