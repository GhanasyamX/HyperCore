using UnityEngine;
using SHS.HyperCore.DI;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// MonoBehaviour component that automatically sets up and manages a saver instance.
    /// Can be used to initialize the saver system and register it with the dependency injection system.
    /// </summary>
    public class SaverManager : MonoBehaviour
    {
        [Header("Saver Configuration")]
        [SerializeField] private SaverType _saverType = SaverType.JsonFile;
        [SerializeField] private string _fileName = "SaveData";
        [SerializeField] private bool _setAsDefault = true;
        [SerializeField] private bool _registerWithDI = true;
        [SerializeField] private bool _autoSaveOnApplicationPause = true;
        [SerializeField] private bool _autoSaveOnApplicationQuit = true;
        [SerializeField] private float _autoSaveInterval = 30f; // Auto-save every 30 seconds

        [Header("Debug")]
        [SerializeField] private bool _enableDebugLogs = false;

        private ISaver _saver;
        private float _lastAutoSaveTime;

        /// <summary>
        /// Gets the managed saver instance.
        /// </summary>
        public ISaver Saver => _saver;

        private void Awake()
        {
            InitializeSaver();
        }

        private void Start()
        {
            _lastAutoSaveTime = Time.time;
        }

        private void Update()
        {
            // Auto-save at intervals
            if (_autoSaveInterval > 0 && Time.time - _lastAutoSaveTime >= _autoSaveInterval)
            {
                AutoSave("Interval");
                _lastAutoSaveTime = Time.time;
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (_autoSaveOnApplicationPause && pauseStatus)
            {
                AutoSave("Application Pause");
            }
        }

        private void OnApplicationQuit()
        {
            if (_autoSaveOnApplicationQuit)
            {
                AutoSave("Application Quit");
            }
        }

        private void OnDestroy()
        {
            // Final save attempt when the manager is destroyed
            AutoSave("Manager Destroy");
        }

        /// <summary>
        /// Initializes the saver based on the configured settings.
        /// </summary>
        private void InitializeSaver()
        {
            try
            {
                // Create the saver instance
                _saver = SaverFactory.CreateSaver(_saverType, _fileName);

                // Set as default if requested
                if (_setAsDefault)
                {
                    SaverFactory.Default = _saver;
                    DebugLog($"Set {_saverType} saver as default with file name '{_fileName}'");
                }

                // Register with dependency injection if requested
                if (_registerWithDI)
                {
                    ServiceLocator.Register<ISaver>(_saver);
                    DebugLog($"Registered {_saverType} saver with dependency injection system");
                }

                DebugLog($"SaverManager initialized successfully with {_saverType} saver");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to initialize SaverManager: {ex.Message}");
            }
        }

        /// <summary>
        /// Performs an auto-save operation.
        /// </summary>
        /// <param name="reason">The reason for the auto-save (for logging).</param>
        private void AutoSave(string reason)
        {
            try
            {
                _saver?.Save();
                DebugLog($"Auto-save completed - Reason: {reason}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Auto-save failed ({reason}): {ex.Message}");
            }
        }

        /// <summary>
        /// Logs debug messages if debug logging is enabled.
        /// </summary>
        /// <param name="message">The message to log.</param>
        private void DebugLog(string message)
        {
            if (_enableDebugLogs)
            {
                Debug.Log($"[SaverManager] {message}");
            }
        }

        /// <summary>
        /// Manually triggers a save operation.
        /// </summary>
        [ContextMenu("Manual Save")]
        public void ManualSave()
        {
            try
            {
                _saver?.Save();
                Debug.Log("[SaverManager] Manual save completed");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SaverManager] Manual save failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Manually triggers a load operation.
        /// </summary>
        [ContextMenu("Manual Load")]
        public void ManualLoad()
        {
            try
            {
                _saver?.Load();
                Debug.Log("[SaverManager] Manual load completed");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SaverManager] Manual load failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Clears all saved data.
        /// </summary>
        [ContextMenu("Clear All Data")]
        public void ClearAllData()
        {
            try
            {
                _saver?.DeleteAll();
                _saver?.Save();
                Debug.Log("[SaverManager] All data cleared");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SaverManager] Failed to clear data: {ex.Message}");
            }
        }
    }
}