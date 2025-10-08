using UnityEngine;
using SHS.HyperCore.Core.Saver;

namespace SHS.HyperCore.Core.Saver.Examples
{
    /// <summary>
    /// Example script demonstrating how to use the HyperCore Saver system.
    /// Attach this to a GameObject to test the saving and loading functionality.
    /// </summary>
    public class SaverExample : MonoBehaviour
    {
        [Header("Test Data")]
        [SerializeField] private string testPlayerName = "TestPlayer";
        [SerializeField] private int testScore = 1000;
        [SerializeField] private float testVolume = 0.75f;
        [SerializeField] private bool testTutorialComplete = true;

        [Header("Controls")]
        [SerializeField] private KeyCode saveKey = KeyCode.S;
        [SerializeField] private KeyCode loadKey = KeyCode.L;
        [SerializeField] private KeyCode clearKey = KeyCode.C;

        private void Start()
        {
            Debug.Log("SaverExample started. Use keys to test:");
            Debug.Log($"Press {saveKey} to save test data");
            Debug.Log($"Press {loadKey} to load and display data");
            Debug.Log($"Press {clearKey} to clear all data");
            
            // Load existing data on start
            LoadTestData();
        }

        private void Update()
        {
            if (Input.GetKeyDown(saveKey))
            {
                SaveTestData();
            }
            else if (Input.GetKeyDown(loadKey))
            {
                LoadTestData();
            }
            else if (Input.GetKeyDown(clearKey))
            {
                ClearAllData();
            }
        }

        /// <summary>
        /// Saves test data using the GameData utility class.
        /// </summary>
        [ContextMenu("Save Test Data")]
        public void SaveTestData()
        {
            Debug.Log("Saving test data...");

            // Save basic types
            GameData.SetString("PlayerName", testPlayerName);
            GameData.SetInt("HighScore", testScore);
            GameData.SetFloat("MasterVolume", testVolume);
            GameData.SetBool("TutorialCompleted", testTutorialComplete);

            // Create and save a complex object
            var playerData = new PlayerData(testPlayerName, 5);
            playerData.AddExperience(250f);
            playerData.AddCoins(500);
            playerData.UnlockLevel(2);
            GameData.SetObject("PlayerData", playerData);

            // Create and save game settings
            var settings = new GameSettings
            {
                masterVolume = testVolume,
                musicVolume = 0.6f,
                sfxVolume = 0.8f,
                fullscreen = true,
                graphicsQuality = 2,
                tutorialCompleted = testTutorialComplete
            };
            GameData.SetObject("GameSettings", settings);

            // Save to persistent storage
            GameData.Save();
            
            Debug.Log("Test data saved successfully!");
        }

        /// <summary>
        /// Loads and displays test data.
        /// </summary>
        [ContextMenu("Load Test Data")]
        public void LoadTestData()
        {
            Debug.Log("Loading test data...");

            // Load basic types
            string playerName = GameData.GetString("PlayerName", "Unknown");
            int highScore = GameData.GetInt("HighScore", 0);
            float volume = GameData.GetFloat("MasterVolume", 1.0f);
            bool tutorialDone = GameData.GetBool("TutorialCompleted", false);

            Debug.Log($"Basic Data - Name: {playerName}, Score: {highScore}, Volume: {volume:F2}, Tutorial: {tutorialDone}");

            // Load complex objects
            var playerData = GameData.GetObject<PlayerData>("PlayerData");
            if (playerData != null)
            {
                Debug.Log($"Player Data - {playerData}");
                Debug.Log($"Level 2 Unlocked: {playerData.IsLevelUnlocked(2)}");
            }
            else
            {
                Debug.Log("No player data found");
            }

            var settings = GameData.GetObject<GameSettings>("GameSettings");
            if (settings != null)
            {
                Debug.Log($"Settings - Master: {settings.masterVolume:F2}, Music: {settings.musicVolume:F2}, Graphics: {settings.graphicsQuality}");
            }
            else
            {
                Debug.Log("No game settings found");
            }

            // Show all saved keys
            string[] allKeys = GameData.GetAllKeys();
            Debug.Log($"All saved keys ({allKeys.Length}): {string.Join(", ", allKeys)}");
        }

        /// <summary>
        /// Clears all saved data.
        /// </summary>
        [ContextMenu("Clear All Data")]
        public void ClearAllData()
        {
            Debug.Log("Clearing all saved data...");
            GameData.DeleteAll();
            GameData.Save();
            Debug.Log("All data cleared!");
        }

        /// <summary>
        /// Demonstrates direct saver usage (alternative to GameData).
        /// </summary>
        [ContextMenu("Direct Saver Example")]
        public void DirectSaverExample()
        {
            Debug.Log("Demonstrating direct saver usage...");

            // Create a specific saver instance
            ISaver customSaver = SaverFactory.CreateJsonFileSaver("CustomSaveFile");

            // Use the saver directly
            customSaver.SetString("CustomKey", "CustomValue");
            customSaver.SetInt("CustomNumber", 42);
            customSaver.Save();

            // Load back the data
            string customValue = customSaver.GetString("CustomKey", "NotFound");
            int customNumber = customSaver.GetInt("CustomNumber", 0);

            Debug.Log($"Custom saver data - Value: {customValue}, Number: {customNumber}");
        }

        /// <summary>
        /// Demonstrates checking for key existence.
        /// </summary>
        [ContextMenu("Check Key Existence")]
        public void CheckKeyExistence()
        {
            Debug.Log("Checking key existence...");

            bool hasPlayerName = GameData.HasKey("PlayerName");
            bool hasNonExistentKey = GameData.HasKey("NonExistentKey");

            Debug.Log($"Has 'PlayerName': {hasPlayerName}");
            Debug.Log($"Has 'NonExistentKey': {hasNonExistentKey}");
        }

        private void OnGUI()
        {
            // Simple on-screen instructions
            GUI.Box(new Rect(10, 10, 300, 120), "Saver Example Controls");
            GUI.Label(new Rect(20, 35, 280, 20), $"Press {saveKey} to Save Data");
            GUI.Label(new Rect(20, 55, 280, 20), $"Press {loadKey} to Load Data");
            GUI.Label(new Rect(20, 75, 280, 20), $"Press {clearKey} to Clear Data");
            GUI.Label(new Rect(20, 95, 280, 20), "Check Console for Output");
        }
    }
}