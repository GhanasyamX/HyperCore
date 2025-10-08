using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// A JSON-based file saver implementation of ISaver.
    /// Stores data in a JSON file in the persistent data path.
    /// </summary>
    public class JsonFileSaver : ISaver
    {
        private readonly string _filePath;
        private readonly Dictionary<string, object> _data;
        private bool _isDirty;

        /// <summary>
        /// Initializes a new instance of JsonFileSaver.
        /// </summary>
        /// <param name="fileName">The name of the file to save data to (without extension).</param>
        public JsonFileSaver(string fileName = "SaveData")
        {
            _filePath = Path.Combine(Application.persistentDataPath, $"{fileName}.json");
            _data = new Dictionary<string, object>();
            _isDirty = false;
            Load();
        }

        public void SetString(string key, string value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
            _isDirty = true;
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
            _isDirty = true;
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value))
            {
                // Handle both direct int values and values that need conversion
                if (value is int intValue)
                    return intValue;
                
                if (value is long longValue && longValue >= int.MinValue && longValue <= int.MaxValue)
                    return (int)longValue;
                
                if (int.TryParse(value.ToString(), out var parsedValue))
                    return parsedValue;
            }
            
            return defaultValue;
        }

        public void SetFloat(string key, float value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
            _isDirty = true;
        }

        public float GetFloat(string key, float defaultValue = 0f)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value))
            {
                // Handle both direct float values and values that need conversion
                if (value is float floatValue)
                    return floatValue;
                
                if (value is double doubleValue)
                    return (float)doubleValue;
                
                if (float.TryParse(value.ToString(), out var parsedValue))
                    return parsedValue;
            }
            
            return defaultValue;
        }

        public void SetBool(string key, bool value)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            _data[key] = value;
            _isDirty = true;
        }

        public bool GetBool(string key, bool defaultValue = false)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value))
            {
                // Handle both direct bool values and values that need conversion
                if (value is bool boolValue)
                    return boolValue;
                
                if (bool.TryParse(value.ToString(), out var parsedValue))
                    return parsedValue;
            }
            
            return defaultValue;
        }

        public void SetObject<T>(string key, T value) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (value == null)
            {
                _data[key] = null;
            }
            else
            {
                try
                {
                    string json = JsonUtility.ToJson(value);
                    _data[key] = json;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to serialize object of type {typeof(T).Name} for key '{key}': {ex.Message}");
                    throw;
                }
            }
            
            _isDirty = true;
        }

        public T GetObject<T>(string key, T defaultValue = null) where T : class
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            if (_data.TryGetValue(key, out var value) && value != null)
            {
                try
                {
                    if (value is string json)
                    {
                        return JsonUtility.FromJson<T>(json);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to deserialize object of type {typeof(T).Name} for key '{key}': {ex.Message}");
                }
            }
            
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

            if (_data.Remove(key))
            {
                _isDirty = true;
            }
        }

        public void DeleteAll()
        {
            _data.Clear();
            _isDirty = true;
        }

        public void Save()
        {
            if (!_isDirty)
                return;

            try
            {
                // Create directory if it doesn't exist
                string directory = Path.GetDirectoryName(_filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Convert dictionary to a serializable wrapper
                var saveWrapper = new SaveDataWrapper();
                foreach (var kvp in _data)
                {
                    saveWrapper.entries.Add(new SaveDataEntry(kvp.Key, kvp.Value));
                }
                
                string json = JsonUtility.ToJson(saveWrapper, true);
                
                // Write to file atomically using a temporary file
                string tempFilePath = _filePath + ".tmp";
                File.WriteAllText(tempFilePath, json);
                
                // Replace the original file with the temporary file
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                }
                File.Move(tempFilePath, _filePath);
                
                _isDirty = false;
                
                Debug.Log($"Data saved successfully to {_filePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save data to {_filePath}: {ex.Message}");
                throw;
            }
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var saveWrapper = JsonUtility.FromJson<SaveDataWrapper>(json);
                        if (saveWrapper?.entries != null)
                        {
                            _data.Clear();
                            foreach (var entry in saveWrapper.entries)
                            {
                                if (!string.IsNullOrEmpty(entry.key))
                                {
                                    // Parse the value based on its type
                                    object parsedValue = ParseValueByType(entry.value, entry.type);
                                    _data[entry.key] = parsedValue;
                                }
                            }
                        }
                    }
                    
                    Debug.Log($"Data loaded successfully from {_filePath}");
                }
                else
                {
                    Debug.Log($"Save file not found at {_filePath}, starting with empty data");
                }
                
                _isDirty = false;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load data from {_filePath}: {ex.Message}");
                _data.Clear();
                _isDirty = false;
            }
        }

        /// <summary>
        /// Parses a string value back to its original type.
        /// </summary>
        private object ParseValueByType(string value, string type)
        {
            if (type == "null" || string.IsNullOrEmpty(value))
                return null;

            return type switch
            {
                "String" => value,
                "Int32" => int.TryParse(value, out var intVal) ? intVal : 0,
                "Single" => float.TryParse(value, out var floatVal) ? floatVal : 0f,
                "Boolean" => bool.TryParse(value, out var boolVal) && boolVal,
                _ => value // Default to string for unknown types or JSON objects
            };
        }

        public string[] GetAllKeys()
        {
            var keys = new string[_data.Count];
            _data.Keys.CopyTo(keys, 0);
            return keys;
        }

        /// <summary>
        /// Saves data automatically when the object is being destroyed or garbage collected.
        /// </summary>
        ~JsonFileSaver()
        {
            if (_isDirty)
            {
                try
                {
                    Save();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to auto-save data in finalizer: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Wrapper class to make Dictionary serializable by Unity's JsonUtility.
        /// </summary>
        [Serializable]
        private class SaveDataWrapper
        {
            [SerializeField]
            public List<SaveDataEntry> entries = new List<SaveDataEntry>();
        }

        /// <summary>
        /// A single key-value entry for serialization.
        /// </summary>
        [Serializable]
        private class SaveDataEntry
        {
            [SerializeField]
            public string key;
            
            [SerializeField]
            public string value;
            
            [SerializeField]
            public string type;

            public SaveDataEntry() { }

            public SaveDataEntry(string k, object v)
            {
                key = k;
                if (v == null)
                {
                    value = "";
                    type = "null";
                }
                else
                {
                    type = v.GetType().Name;
                    value = v.ToString();
                }
            }
        }
    }
}