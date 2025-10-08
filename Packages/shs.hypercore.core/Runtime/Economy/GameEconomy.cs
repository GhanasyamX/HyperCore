using System;
using SHS.HyperCore.Core.Saver;
using SHS.HyperCore.Utils.SpecialClasses;
using UnityEngine;

namespace SHS.HyperCore.Economy
{
    /// <summary>
    /// A generic game economy class to manage different types of in-game items or currencies.
    /// Uses a saver to persist data and a dictionary to track item balances.
    /// The item types are defined by an enum passed as a generic parameter.
    /// Create an enum for your item types and use it to instantiate the GameEconomy.
    /// </summary>
    /// <typeparam name="T"></typeparam>

    public class GameEconomy<T> where T : Enum
    {
        private ISaver saver;
        private SerializableDictionary<T, long> availableItems = new();

        public GameEconomy(ISaver saver)
        {
            this.saver = saver;
            Load();
        }

        public void Load()
        {
            var json = saver.GetString("GameEconomy", "{}");
            JsonUtility.FromJsonOverwrite(json, availableItems);
        }

        public void Save()
        {
            var json = JsonUtility.ToJson(availableItems);
            saver.SetString("GameEconomy", json);
        }

        public void AddItems(T itemType, long amount)
        {
            if (availableItems.TryGetValue(itemType, out var currentAmount))
            {
                availableItems[itemType] = currentAmount + amount;
            }
            else
            {
                availableItems[itemType] = amount;
            }
            Save();
        }

        public void SpendItems(T itemType, long amount)
        {
            if (availableItems.TryGetValue(itemType, out var currentAmount) && currentAmount >= amount)
            {
                availableItems[itemType] = currentAmount - amount;
                if(availableItems[itemType] == 0)
                {
                    availableItems.Remove(itemType);
                }
                Save();
                return;
            }
            throw new InvalidOperationException($"Not enough items of type {itemType} to spend.");
        }

        public long GetAvailableBalance(T itemType)
        {
            return availableItems.TryGetValue(itemType, out var amount) ? amount : 0;
        }

        public void Clear()
        {
            availableItems.Clear();
            Save();
        }

        public override string ToString()
        {
            var entries = new System.Text.StringBuilder();
            foreach (var kvp in availableItems)
            {
                entries.AppendLine($"{kvp.Key}: {kvp.Value}");
            }
            return entries.ToString();
        }

        public SerializableDictionary<T, long> GetAllBalances()
        {
            return availableItems;
        }

        public bool HasBalance(T itemType, long amount)
        {
            return availableItems.TryGetValue(itemType, out var currentAmount) && currentAmount >= amount;
        }

    }
}