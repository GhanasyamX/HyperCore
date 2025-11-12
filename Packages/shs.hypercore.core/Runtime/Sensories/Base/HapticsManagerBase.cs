using System;
using System.Collections.Generic;
using SHS.HyperCore.DI;
using SHS.HyperCore.Runtime.Utils;
using SHS.HyperCore.Sensories;
using UnityEngine;

namespace SHS.HyperCore.Runtime.Sensories
{
    public abstract class HapticsManagerBase : SensoryBaseManager, IHaptics
    {
        private readonly List<IHapticsProvider> _providers = new();
        private readonly IHapticsProvider _nullProvider = new NullHapticsProvider();
        private IHapticsProvider _activeProvider;
        private bool _isActive = true;

        protected IReadOnlyList<IHapticsProvider> Providers => _providers;

        protected IHapticsProvider ActiveProvider => _activeProvider ?? _nullProvider;

        public override bool IsAvailable => _isActive && ActiveProvider.IsAvailable;

        protected override void Awake()
        {
            base.Awake();
            RefreshProviders();
            ServiceLocator.Register<IHaptics>(this);
        }

        protected virtual void OnEnable()
        {
            RefreshProviders();
        }

        protected virtual void OnValidate()
        {
            if (!Application.isPlaying)
            {
                RefreshProviders();
            }
        }

        public override void Activate()
        {
            _isActive = true;
            RefreshProviders();
        }

        public override void Deactivate()
        {
            _isActive = false;
        }

        public virtual bool Supports(HapticType type)
        {
            if (!_isActive)
            {
                return false;
            }

            return ActiveProvider.Supports(type);
        }

        public virtual bool TryTrigger(HapticType type, float intensity = 1f)
        {
            if (!_isActive)
            {
                return false;
            }

            intensity = Mathf.Clamp01(intensity);
            return ActiveProvider.TryTrigger(type, intensity);
        }

        public virtual bool TryTriggerPattern(string patternId)
        {
            if (!_isActive)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(patternId))
            {
                return false;
            }

            return ActiveProvider.TryTriggerPattern(patternId);
        }

        protected void RefreshProviders()
        {
            _providers.Clear();

            var providers = GetProviders() ?? Array.Empty<IHapticsProvider>();

            foreach (var provider in providers)
            {
                if (provider == null || _providers.Contains(provider))
                {
                    continue;
                }

                _providers.Add(provider);
            }

            _activeProvider = SelectActiveProvider(_providers) ?? _nullProvider;
        }

        protected abstract IEnumerable<IHapticsProvider> GetProviders();

        protected virtual IHapticsProvider SelectActiveProvider(IReadOnlyList<IHapticsProvider> providers)
        {
            foreach (var provider in providers)
            {
                if (provider != null && provider.IsAvailable)
                {
                    return provider;
                }
            }

            return _nullProvider;
        }

        private sealed class NullHapticsProvider : IHapticsProvider
        {
            public string Id => "Null";
            public bool IsAvailable => false;
            public bool Supports(HapticType type) => false;
            public bool TryTrigger(HapticType type, float intensity) => false;
            public bool TryTriggerPattern(string patternId) => false;
        }
    }
}
