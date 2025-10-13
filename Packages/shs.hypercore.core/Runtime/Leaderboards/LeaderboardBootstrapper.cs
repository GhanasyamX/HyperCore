using System;
using System.Collections.Generic;
using System.IO;
using SHS.HyperCore.Core.Saver;
using SHS.HyperCore.DI;
using UnityEngine;

namespace SHS.HyperCore.Leaderboards
{
    public static class LeaderboardBootstrapper
    {
        private const int DefaultMaxEntries = 10;
        private const string SeedResourcePath = "LeaderboardSeeds/default_leaderboard";

        private static IReadOnlyList<(string name, int score)> cachedSeedEntries;

        public static ILeaderboardService EnsureService(int maxEntries = DefaultMaxEntries)
        {
            var existing = ServiceLocator.Get<ILeaderboardService>();
            if (existing != null)
            {
                SeedDefaultsIfNeeded(existing);
                return existing;
            }

            var saver = ServiceLocator.Get<ISaver>() ?? SaverFactory.Default;
            var service = new LeaderboardService(saver, maxEntries);
            ServiceLocator.Register<ILeaderboardService>(service);
            SeedDefaultsIfNeeded(service);
            return service;
        }

        private static void SeedDefaultsIfNeeded(ILeaderboardService service)
        {
            if (service == null || service.Entries.Count > 0)
            {
                return;
            }

            foreach (var (name, score) in LoadSeedEntries())
            {
                service.TryAddScore(score, name);
            }
        }

        private static IReadOnlyList<(string name, int score)> LoadSeedEntries()
        {
            if (cachedSeedEntries != null)
            {
                return cachedSeedEntries;
            }

            var asset = Resources.Load<TextAsset>(SeedResourcePath);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text))
            {
                cachedSeedEntries = Array.Empty<(string, int)>();
                return cachedSeedEntries;
            }

            var entries = new List<(string name, int score)>();

            try
            {
                using var reader = new StringReader(asset.text);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    {
                        continue;
                    }

                    var parts = line.Split(',');
                    if (parts.Length < 2)
                    {
                        continue;
                    }

                    var name = parts[0].Trim();
                    if (!int.TryParse(parts[1].Trim(), out var score))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(name))
                    {
                        name = "Player";
                    }

                    entries.Add((name, Mathf.Max(0, score)));
                }
            }
            finally
            {
                if (asset != null)
                {
                    Resources.UnloadAsset(asset);
                }
            }

            cachedSeedEntries = entries;
            return cachedSeedEntries;
        }
    }
}
