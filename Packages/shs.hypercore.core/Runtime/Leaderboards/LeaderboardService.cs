using System;
using System.Collections.Generic;
using System.Linq;
using SHS.HyperCore.Core.Saver;
using UnityEngine;

namespace SHS.HyperCore.Leaderboards
{
    /// <summary>
    /// Default implementation of the leaderboard service that persists entries via ISaver.
    /// </summary>
    public class LeaderboardService : ILeaderboardService
    {
        private const string SaveKey = "hypercore.leaderboard";

        private readonly ISaver saver;
        private readonly LeaderboardData data = new LeaderboardData();
        private readonly List<LeaderboardEntry> cachedEntries = new List<LeaderboardEntry>();

        public LeaderboardService(ISaver saver, int maxEntries = 10)
        {
            if (maxEntries < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxEntries), "Leaderboard must keep at least one score.");
            }

            this.saver = saver ?? throw new ArgumentNullException(nameof(saver));
            MaxEntries = maxEntries;
            Load();
        }

        public int MaxEntries { get; }

        public IReadOnlyList<LeaderboardEntry> Entries => cachedEntries;

        public bool TryAddScore(int score, string playerName = null)
        {
            if (score < 0)
            {
                Debug.LogWarning($"[Leaderboard] Ignoring negative score {score}.");
                return false;
            }

            var normalizedName = NormalizeName(playerName);
            var entries = data.Entries;
            var existingEntry = entries.FirstOrDefault(e =>
                e != null && string.Equals(NormalizeName(e.PlayerName), normalizedName, StringComparison.OrdinalIgnoreCase));

            if (existingEntry != null)
            {
                if (score <= existingEntry.Score)
                {
                    return false;
                }

                existingEntry.Score = score;
                existingEntry.AchievedAt = DateTime.UtcNow;
                existingEntry.PlayerName = normalizedName;
                Save();
                RefreshCache();
                return true;
            }

            var entry = new LeaderboardEntry
            {
                PlayerName = normalizedName,
                Score = score,
                AchievedAt = DateTime.UtcNow
            };

            entries.Add(entry);
            entries.Sort(CompareEntries);

            var index = entries.IndexOf(entry);
            if (index < 0)
            {
                entries.Remove(entry);
                return false;
            }

            if (index >= MaxEntries)
            {
                entries.RemoveAt(index);
                return false;
            }

            if (entries.Count > MaxEntries)
            {
                entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
            }

            Save();
            RefreshCache();
            return true;
        }

        public IReadOnlyList<LeaderboardEntry> GetTopEntries(int count)
        {
            if (count <= 0 || cachedEntries.Count == 0)
            {
                return Array.Empty<LeaderboardEntry>();
            }

            count = Mathf.Min(count, cachedEntries.Count);
            return cachedEntries.Take(count).ToArray();
        }

        public void Clear()
        {
            data.Entries.Clear();
            Save();
            RefreshCache();
        }

        public void Load()
        {
            try
            {
                var json = saver.GetString(SaveKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    var loaded = JsonUtility.FromJson<LeaderboardData>(json);
                    data.Entries.Clear();
                    if (loaded?.Entries != null)
                    {
                        data.Entries.AddRange(loaded.Entries.Where(e => e != null));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Leaderboard] Failed to load scores: {ex.Message}");
                data.Entries.Clear();
            }

            SortAndTrim();
            RefreshCache();
        }

        public void Save()
        {
            SortAndTrim();
            try
            {
                var json = JsonUtility.ToJson(data, true);
                saver.SetString(SaveKey, json);
                saver.Save();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Leaderboard] Failed to save scores: {ex.Message}");
            }
        }

        private void SortAndTrim()
        {
            var entries = data.Entries;
            entries.Sort(CompareEntries);

            var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < entries.Count;)
            {
                var current = entries[i];
                var normalizedName = NormalizeName(current?.PlayerName);

                if (current == null || !seenNames.Add(normalizedName))
                {
                    entries.RemoveAt(i);
                    continue;
                }

                i++;
            }

            if (entries.Count > MaxEntries)
            {
                entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
            }
        }

        private void RefreshCache()
        {
            cachedEntries.Clear();
            cachedEntries.AddRange(data.Entries);
        }

        private static int CompareEntries(LeaderboardEntry a, LeaderboardEntry b)
        {
            if (ReferenceEquals(a, b))
            {
                return 0;
            }

            if (a == null)
            {
                return 1;
            }

            if (b == null)
            {
                return -1;
            }

            var scoreComparison = b.Score.CompareTo(a.Score);
            if (scoreComparison != 0)
            {
                return scoreComparison;
            }

            return a.AchievedAt.CompareTo(b.AchievedAt);
        }

        private static string NormalizeName(string playerName)
        {
            return string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        }
    }
}
