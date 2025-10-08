namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// Static utility class that provides convenient access to the default saver.
    /// Acts similar to Unity's PlayerPrefs but uses the configured saver system.
    /// </summary>
    public static class GameData
    {
        /// <summary>
        /// Gets the default saver instance.
        /// </summary>
        private static ISaver Saver => SaverFactory.Default;

        /// <summary>
        /// Saves a string value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The string value to save.</param>
        public static void SetString(string key, string value)
        {
            Saver.SetString(key, value);
        }

        /// <summary>
        /// Retrieves a string value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved string value or the default value if not found.</returns>
        public static string GetString(string key, string defaultValue = "")
        {
            return Saver.GetString(key, defaultValue);
        }

        /// <summary>
        /// Saves an integer value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The integer value to save.</param>
        public static void SetInt(string key, int value)
        {
            Saver.SetInt(key, value);
        }

        /// <summary>
        /// Retrieves an integer value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved integer value or the default value if not found.</returns>
        public static int GetInt(string key, int defaultValue = 0)
        {
            return Saver.GetInt(key, defaultValue);
        }

        /// <summary>
        /// Saves a float value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The float value to save.</param>
        public static void SetFloat(string key, float value)
        {
            Saver.SetFloat(key, value);
        }

        /// <summary>
        /// Retrieves a float value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved float value or the default value if not found.</returns>
        public static float GetFloat(string key, float defaultValue = 0f)
        {
            return Saver.GetFloat(key, defaultValue);
        }

        /// <summary>
        /// Saves a boolean value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The boolean value to save.</param>
        public static void SetBool(string key, bool value)
        {
            Saver.SetBool(key, value);
        }

        /// <summary>
        /// Retrieves a boolean value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved boolean value or the default value if not found.</returns>
        public static bool GetBool(string key, bool defaultValue = false)
        {
            return Saver.GetBool(key, defaultValue);
        }

        /// <summary>
        /// Saves a serializable object as JSON with the specified key.
        /// </summary>
        /// <typeparam name="T">The type of object to save (must be serializable).</typeparam>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The object to save.</param>
        public static void SetObject<T>(string key, T value) where T : class
        {
            Saver.SetObject(key, value);
        }

        /// <summary>
        /// Retrieves a serializable object from JSON by key.
        /// </summary>
        /// <typeparam name="T">The type of object to retrieve (must be serializable).</typeparam>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved object or the default value if not found.</returns>
        public static T GetObject<T>(string key, T defaultValue = null) where T : class
        {
            return Saver.GetObject(key, defaultValue);
        }

        /// <summary>
        /// Checks if a key exists in the saved data.
        /// </summary>
        /// <param name="key">The key to check.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        public static bool HasKey(string key)
        {
            return Saver.HasKey(key);
        }

        /// <summary>
        /// Deletes a saved value by key.
        /// </summary>
        /// <param name="key">The key to delete.</param>
        public static void DeleteKey(string key)
        {
            Saver.DeleteKey(key);
        }

        /// <summary>
        /// Deletes all saved data.
        /// </summary>
        public static void DeleteAll()
        {
            Saver.DeleteAll();
        }

        /// <summary>
        /// Forces immediate save of all pending changes to persistent storage.
        /// </summary>
        public static void Save()
        {
            Saver.Save();
        }

        /// <summary>
        /// Reloads data from persistent storage, discarding any unsaved changes.
        /// </summary>
        public static void Load()
        {
            Saver.Load();
        }

        /// <summary>
        /// Gets all keys currently stored in the saver.
        /// </summary>
        /// <returns>An array of all stored keys.</returns>
        public static string[] GetAllKeys()
        {
            return Saver.GetAllKeys();
        }
    }
}