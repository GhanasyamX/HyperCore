using System;
using UnityEngine;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Base behaviour for plug and play IAP modules. On awake the module registers with the manager
    /// and receives its configuration payload.
    /// </summary>
    public abstract class IAPModuleBase : MonoBehaviour
    {
        [SerializeField] private string iapId;

        public string IapId => iapId;
        protected IAPModuleConfiguration Configuration { get; private set; }

        protected virtual void Awake()
        {
            var manager = IAPManager.Instance ?? FindObjectOfType<IAPManager>();
            if (manager != null)
            {
                manager.RegisterModule(this);
            }
            else
            {
                Debug.LogWarning("[IAP] Manager not present in scene when module awoke.");
            }
        }

        protected virtual void OnDestroy()
        {
            var manager = IAPManager.Instance ?? FindObjectOfType<IAPManager>();
            if (manager != null)
            {
                manager.UnregisterModule(this);
            }
        }

        internal void ReceiveConfiguration(IAPModuleConfiguration configuration)
        {
            Configuration = configuration;
            OnConfigurationReceived(configuration);
        }

        protected void RequestPurchase(Action<bool, string> onPurchaseComplete)
        {
            var manager = IAPManager.Instance ?? FindObjectOfType<IAPManager>();
            if (manager == null)
            {
                onPurchaseComplete?.Invoke(false, "IAP Manager not available.");
                return;
            }

            manager.ProcessPurchaseRequest(this, onPurchaseComplete);
        }

        protected abstract void OnConfigurationReceived(IAPModuleConfiguration configuration);
    }
}
