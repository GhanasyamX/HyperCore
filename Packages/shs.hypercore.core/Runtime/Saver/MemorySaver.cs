using System;
using System.Collections.Generic;
using UnityEngine;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// An in-memory saver implementation of ISaver.
    /// Data is stored in memory and lost when the application closes.
    /// Useful for temporary data or testing purposes.
    /// </summary>
    public class MemorySaver : ISaver
    {
        private readonly Dictionary<string, object> _data;

        /// <summary>
        /// Initializes a new instance of MemorySaver.
        /// </summary>
        public MemorySaver()
        {
            _data = new Dictionary<string, object>();
        }

        public void SetString(string key, string value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
        }

        public string GetString(string key, string defaultValue = "")
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            return _data.TryGetValue(key, out var value) && value is string str ? str : defaultValue;
        }

        public void SetInt(string key, int value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value) && value is int intValue)
                return intValue;
            
            return defaultValue;
        }

        public void SetFloat(string key, float value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
        }

        public float GetFloat(string key, float defaultValue = 0f)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value) && value is float floatValue)
                return floatValue;
            
            return defaultValue;
        }

        public void SetBool(string key, bool value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
        }

        public bool GetBool(string key, bool defaultValue = false)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value) && value is bool boolValue)
                return boolValue;
            
            return defaultValue;
        }

        public void SetObject<T>(string key, T value) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
        }

        public T GetObject<T>(string key, T defaultValue = null) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value) && value is T typedValue)
                return typedValue;
            
            return defaultValue;
        }

        public bool HasKey(string key)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            return _data.ContainsKey(key);
        }

        public void DeleteKey(string key)
        {
            if (string.IsNullOrEmpty(key))
                return;

            _data.Remove(key);
        }

        public void DeleteAll()
        {
            _data.Clear();
        }

        public void Save()
        {
            // No-op for memory saver as data is always "saved" in memory
            Debug.Log("MemorySaver: Save() called - data is already in memory");
        }

        public void Load()
        {
            // No-op for memory saver as there's nothing to load from
            Debug.Log("MemorySaver: Load() called - no persistent storage to load from");
        }

        public string[] GetAllKeys()
        {
            var keys = new string[_data.Count];
            _data.Keys.CopyTo(keys, 0);
            return keys;
        }
    }
}