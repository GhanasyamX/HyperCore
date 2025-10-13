using System;
using System.Collections.Generic;
using SHS.HyperCore.DI;
using UnityEngine;

namespace SHS.HyperCore.Analytics
{
    /// <summary>
    /// MonoBehaviour bootstrapper that wires up the analytics service, optionally registers it in the DI container,
    /// and exposes helpers to update shared context values.
    /// </summary>
    public class AnalyticsManager : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private MonoBehaviour[] _destinationBehaviours;
        [SerializeField] private bool _fallbackToDebugDestination = true;
        [SerializeField] private bool _registerWithDI = true;

        [Header("Context")]
        [SerializeField] private bool _generateSessionIdOnAwake = true;
        [SerializeField] private string _buildLabel;

        private readonly List<IAnalyticsDestination> _runtimeDestinations = new List<IAnalyticsDestination>();
        private RuntimeAnalyticsContextProvider _contextProvider;
        private AnalyticsService _analyticsService;

        /// <summary>
        /// Exposes the constructed analytics service instance.
        /// </summary>
        public IAnalytics Analytics => _analyticsService;

        private void Awake()
        {
            BuildDestinations();
            InitializeAnalyticsService();
        }

        private void Start()
        {
            if (_generateSessionIdOnAwake)
            {
                SetSessionId(Guid.NewGuid().ToString("N"));
            }

            if (!string.IsNullOrWhiteSpace(_buildLabel))
            {
                SetBuildLabel(_buildLabel);
            }
        }

        /// <summary>
        /// Convenience wrapper around the analytics service for local dispatching.
        /// </summary>
        public void SendEvent(string eventName, IReadOnlyDictionary<string, object> properties = null)
        {
            _analyticsService?.SendEvent(eventName, properties);
        }

        public void SetPlayerId(string playerId)
        {
            _contextProvider?.SetPlayerId(playerId);
        }

        public void SetSessionId(string sessionId)
        {
            _contextProvider?.SetSessionId(sessionId);
        }

        public void SetBuildLabel(string buildLabel)
        {
            _contextProvider?.SetBuildLabel(buildLabel);
        }

        private void BuildDestinations()
        {
            _runtimeDestinations.Clear();

            if (_destinationBehaviours != null)
            {
                foreach (var behaviour in _destinationBehaviours)
                {
                    if (behaviour == null)
                    {
                        continue;
                    }

                    if (behaviour is IAnalyticsDestination destination)
                    {
                        _runtimeDestinations.Add(destination);
                    }
                    else
                    {
                        Debug.LogWarning($"[Analytics] Behaviour '{behaviour.name}' does not implement IAnalyticsDestination and will be ignored.");
                    }
                }
            }

            if (_runtimeDestinations.Count == 0 && _fallbackToDebugDestination)
            {
                _runtimeDestinations.Add(new DebugAnalyticsDestination());
            }
        }

        private void InitializeAnalyticsService()
        {
            _contextProvider = new RuntimeAnalyticsContextProvider();
            _analyticsService = new AnalyticsService(_runtimeDestinations, new[] { _contextProvider });

            if (_registerWithDI)
            {
                ServiceLocator.Register<IAnalytics>(_analyticsService);
            }
        }
    }
}
