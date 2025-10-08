using System;
using System.Collections;
using System.Collections.Generic;
using SHS.HyperCore.Core.Saver;
using SHS.HyperCore.DI;
using UnityEngine;
using UnityEngine.Events;

namespace SHS.HyperCore.Session
{
    public class DependencyVerifier : MonoBehaviour
    {
        private static readonly Type[] DefaultRequiredTypes =
        {
            typeof(ISaver)
        };

        [SerializeField]
        private DependencyVerifierConfig dependencyConfig;

        public bool IsReady { get; private set; }

        private readonly List<Type> _requiredTypes = new();

        private UnityAction listeners;

        void Awake()
        {
            RefreshRequiredTypes();
            StartCoroutine(CheckDependenciesRoutine());
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                RefreshRequiredTypes();
            }
        }
#endif

        private IEnumerator CheckDependenciesRoutine()
        {
            while (!CheckAllDependencies())
            {
                yield return null; // Wait for the next frame
            }
            IsReady = true;
            listeners?.Invoke();
            listeners = null; // Clear listeners after invoking
        }

        public void ListenAllDependencyReady(UnityAction onReady)
        {
            if (IsReady)
            {
                onReady?.Invoke();
            }
            else
            {
                listeners += onReady;
            }
        }

        private bool CheckAllDependencies()
        {
            foreach (var type in _requiredTypes)
            {
                var service = ServiceLocator.Get(type);
                if (service == null)
                {
                    return false;
                }
            }
            return true;
        }

        private void RefreshRequiredTypes()
        {
            _requiredTypes.Clear();

            if (dependencyConfig != null)
            {
                dependencyConfig.FillDependencyList(_requiredTypes);

                if (_requiredTypes.Count == 0)
                {
                    Debug.LogWarning(
                        $"DependencyVerifier '{name}' has no dependencies configured in '{dependencyConfig.name}'.");
                }
            }
            else
            {
                _requiredTypes.AddRange(DefaultRequiredTypes);
            }
        }
    }
}
