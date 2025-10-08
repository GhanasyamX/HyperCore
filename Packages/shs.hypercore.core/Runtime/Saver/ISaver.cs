using System;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// Interface for a generic saving and loading system.
    /// Provides methods to save and load various data types with keys.
    /// </summary>
    public interface ISaver
    {
        /// <summary>
        /// Saves a string value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The string value to save.</param>
        void SetString(string key, string value);

        /// <summary>
        /// Retrieves a string value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved string value or the default value if not found.</returns>
        string GetString(string key, string defaultValue = "");

        /// <summary>
        /// Saves an integer value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The integer value to save.</param>
        void SetInt(string key, int value);

        /// <summary>
        /// Retrieves an integer value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved integer value or the default value if not found.</returns>
        int GetInt(string key, int defaultValue = 0);

        /// <summary>
        /// Saves a float value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The float value to save.</param>
        void SetFloat(string key, float value);

        /// <summary>
        /// Retrieves a float value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved float value or the default value if not found.</returns>
        float GetFloat(string key, float defaultValue = 0f);

        /// <summary>
        /// Saves a boolean value with the specified key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The boolean value to save.</param>
        void SetBool(string key, bool value);

        /// <summary>
        /// Retrieves a boolean value by key.
        /// </summary>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved boolean value or the default value if not found.</returns>
        bool GetBool(string key, bool defaultValue = false);

        /// <summary>
        /// Saves a serializable object as JSON with the specified key.
        /// </summary>
        /// <typeparam name="T">The type of object to save (must be serializable).</typeparam>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="value">The object to save.</param>
        void SetObject<T>(string key, T value) where T : class;

        /// <summary>
        /// Retrieves a serializable object from JSON by key.
        /// </summary>
        /// <typeparam name="T">The type of object to retrieve (must be serializable).</typeparam>
        /// <param name="key">The key to identify the saved value.</param>
        /// <param name="defaultValue">The default value to return if the key doesn't exist.</param>
        /// <returns>The saved object or the default value if not found.</returns>
        T GetObject<T>(string key, T defaultValue = null) where T : class;

        /// <summary>
        /// Checks if a key exists in the saved data.
        /// </summary>
        /// <param name="key">The key to check.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        bool HasKey(string key);

        /// <summary>
        /// Deletes a saved value by key.
        /// </summary>
        /// <param name="key">The key to delete.</param>
        void DeleteKey(string key);

        /// <summary>
        /// Deletes all saved data.
        /// </summary>
        void DeleteAll();

        /// <summary>
        /// Forces immediate save of all pending changes to persistent storage.
        /// </summary>
        void Save();

        /// <summary>
        /// Reloads data from persistent storage, discarding any unsaved changes.
        /// </summary>
        void Load();

        /// <summary>
        /// Gets all keys currently stored in the saver.
        /// </summary>
        /// <returns>An array of all stored keys.</returns>
        string[] GetAllKeys();
    }
}