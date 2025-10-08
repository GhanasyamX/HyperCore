using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



namespace SHS.HyperCore.Utils.SpecialClasses
{
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver, IEnumerable<KeyValuePair<TKey, TValue>>
    {
        [SerializeField]
        private List<DataPair<TKey, TValue>> pairs = new();

        private Dictionary<TKey, TValue> dictionary = new();

        private void EnsureDictionary()
        {
            if (dictionary != null) return;

            dictionary = new Dictionary<TKey, TValue>();
            foreach (var pair in pairs)
            {
                if (!dictionary.ContainsKey(pair.Key))
                    dictionary.Add(pair.Key, pair.Value);
            }
        }

        public TValue this[TKey key]
        {
            get
            {
                EnsureDictionary();
                return dictionary[key];
            }
            set
            {
                EnsureDictionary();
                if (dictionary.ContainsKey(key))
                {
                    dictionary[key] = value;
                    var existing = pairs.Find(p => EqualityComparer<TKey>.Default.Equals(p.Key, key));
                    if (existing != null)
                        existing.Value = value;
                }
                else
                {
                    dictionary[key] = value;
                    pairs.Add(new DataPair<TKey, TValue>(key, value));
                }
            }
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            EnsureDictionary();
            return dictionary.TryGetValue(key, out value);
        }

        public bool ContainsKey(TKey key)
        {
            EnsureDictionary();
            return dictionary.ContainsKey(key);
        }

        public void Remove(TKey key)
        {
            EnsureDictionary();
            if (dictionary.Remove(key))
                pairs.RemoveAll(p => EqualityComparer<TKey>.Default.Equals(p.Key, key));
        }

        public void Clear()
        {
            dictionary?.Clear();
            pairs.Clear();
        }

        public int Count
        {
            get
            {
                EnsureDictionary();
                return dictionary.Count;
            }
        }

        public List<DataPair<TKey, TValue>> ToList() => new(pairs);

        public Dictionary<TKey, TValue> ToDictionary()
        {
            EnsureDictionary();
            return new Dictionary<TKey, TValue>(dictionary);
        }

        public void OnBeforeSerialize()
        {
            // Rebuild the list from the dictionary before Unity serializes it
            if (dictionary == null) return;

            pairs.Clear();
            foreach (var kvp in dictionary)
                pairs.Add(new DataPair<TKey, TValue>(kvp.Key, kvp.Value));
        }

        public void OnAfterDeserialize()
        {
            // Rebuild the dictionary from the list after Unity deserializes it
            dictionary = new Dictionary<TKey, TValue>();
            foreach (var pair in pairs)
            {
                if (!dictionary.ContainsKey(pair.Key))
                    dictionary.Add(pair.Key, pair.Value);
            }
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            EnsureDictionary();
            return dictionary.GetEnumerator();
        }

        public ICollection<TKey> Keys
        {
            get
            {
                EnsureDictionary();
                return dictionary.Keys;
            }
        }

        public ICollection<TValue> Values
        {
            get
            {
                EnsureDictionary();
                return dictionary.Values;
            }
        }

        public void Add(TKey key, TValue value)
        {
            EnsureDictionary();

            if (dictionary.ContainsKey(key))
                throw new ArgumentException($"An element with the key '{key}' already exists in the dictionary.");

            dictionary[key] = value;
            pairs.Add(new DataPair<TKey, TValue>(key, value));
        }

        public SerializableDictionary<TKey, TValue> Clone()
        {
            var clone = new SerializableDictionary<TKey, TValue>
            {
                dictionary = new Dictionary<TKey, TValue>(dictionary),
                pairs = new List<DataPair<TKey, TValue>>(pairs)
            };
            return clone;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}