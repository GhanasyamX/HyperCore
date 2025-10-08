using System;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// Example serializable data class to demonstrate how to save custom objects.
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        public string playerName = "";
        public int level = 1;
        public float experience = 0f;
        public int coins = 0;
        public bool[] unlockedLevels = new bool[10];
        public DateTime lastPlayDate = DateTime.Now;

        /// <summary>
        /// Default constructor for deserialization.
        /// </summary>
        public PlayerData()
        {
            // Initialize with default values
            for (int i = 0; i < unlockedLevels.Length; i++)
            {
                unlockedLevels[i] = i == 0; // Only first level unlocked by default
            }
        }

        /// <summary>
        /// Constructor with parameters.
        /// </summary>
        public PlayerData(string name, int playerLevel = 1)
        {
            playerName = name;
            level = playerLevel;
            
            // Initialize unlocked levels
            unlockedLevels = new bool[10];
            for (int i = 0; i < unlockedLevels.Length; i++)
            {
                unlockedLevels[i] = i < playerLevel; // Unlock levels up to current level
            }
        }

        /// <summary>
        /// Adds experience and handles level ups.
        /// </summary>
        public void AddExperience(float amount)
        {
            experience += amount;
            
            // Simple level up logic (100 exp per level)
            while (experience >= level * 100f && level < 100)
            {
                experience -= level * 100f;
                level++;
                
                // Unlock the next level if available
                if (level - 1 < unlockedLevels.Length)
                {
                    unlockedLevels[level - 1] = true;
                }
            }
        }

        /// <summary>
        /// Adds coins to the player's total.
        /// </summary>
        public void AddCoins(int amount)
        {
            coins = Math.Max(0, coins + amount);
        }

        /// <summary>
        /// Unlocks a specific level.
        /// </summary>
        public void UnlockLevel(int levelIndex)
        {
            if (levelIndex >= 0 && levelIndex < unlockedLevels.Length)
            {
                unlockedLevels[levelIndex] = true;
            }
        }

        /// <summary>
        /// Checks if a level is unlocked.
        /// </summary>
        public bool IsLevelUnlocked(int levelIndex)
        {
            return levelIndex >= 0 && levelIndex < unlockedLevels.Length && unlockedLevels[levelIndex];
        }

        /// <summary>
        /// Updates the last play date to now.
        /// </summary>
        public void UpdateLastPlayDate()
        {
            lastPlayDate = DateTime.Now;
        }

        /// <summary>
        /// Returns a string representation of the player data.
        /// </summary>
        public override string ToString()
        {
            return $"Player: {playerName}, Level: {level}, XP: {experience:F1}, Coins: {coins}";
        }
    }

    /// <summary>
    /// Example game settings data class.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        public float masterVolume = 1.0f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 1.0f;
        public bool fullscreen = true;
        public int graphicsQuality = 2; // 0=Low, 1=Medium, 2=High
        public string language = "English";
        public bool tutorialCompleted = false;

        /// <summary>
        /// Default constructor with sensible defaults.
        /// </summary>
        public GameSettings()
        {
            // Defaults are set in field initializers
        }

        /// <summary>
        /// Validates and clamps values to acceptable ranges.
        /// </summary>
        public void ValidateSettings()
        {
            masterVolume = Math.Max(0f, Math.Min(1f, masterVolume));
            musicVolume = Math.Max(0f, Math.Min(1f, musicVolume));
            sfxVolume = Math.Max(0f, Math.Min(1f, sfxVolume));
            graphicsQuality = Math.Max(0, Math.Min(2, graphicsQuality));
            
            if (string.IsNullOrEmpty(language))
            {
                language = "English";
            }
        }
    }
}