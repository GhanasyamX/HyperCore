using System;
using System.Collections.Generic;
using System.Linq;
using SHS.HyperCore.DI;
using UnityEngine;

namespace SHS.HyperCore.Leaderboards
{
    /// <summary>
    /// Simulates rival players by periodically tweaking dummy leaderboard entries.
    /// </summary>
    public class DummyLeaderboardAgent : MonoBehaviour
    {
        [Header("Timing")]
        [SerializeField] private float minUpdateIntervalSeconds = 30f;
        [SerializeField] private float maxUpdateIntervalSeconds = 90f;

        [Header("Score Drift")]
        [SerializeField] private Vector2Int scoreDeltaRange = new Vector2Int(5, 20);
        [SerializeField, Range(0f, 1f)] private float decreaseProbability = 0.35f;

        [Header("Protection")]
        [SerializeField] private List<string> protectedNames = new List<string> { "Player" };

        private ILeaderboardService leaderboard;
        private Coroutine agentRoutine;

        private void OnEnable()
        {
            leaderboard = ServiceLocator.Get<ILeaderboardService>() ?? LeaderboardBootstrapper.EnsureService();
            agentRoutine ??= StartCoroutine(RunAgent());
        }

        private void OnDisable()
        {
            if (agentRoutine != null)
            {
                StopCoroutine(agentRoutine);
                agentRoutine = null;
            }
        }

        private void OnValidate()
        {
            minUpdateIntervalSeconds = Mathf.Max(5f, minUpdateIntervalSeconds);
            maxUpdateIntervalSeconds = Mathf.Max(minUpdateIntervalSeconds, maxUpdateIntervalSeconds);

            if (scoreDeltaRange.x < 0 || scoreDeltaRange.y < 0)
            {
                scoreDeltaRange.x = Mathf.Max(0, scoreDeltaRange.x);
                scoreDeltaRange.y = Mathf.Max(scoreDeltaRange.x, scoreDeltaRange.y);
            }

            decreaseProbability = Mathf.Clamp01(decreaseProbability);

            if (protectedNames == null)
            {
                protectedNames = new List<string> { "Player" };
            }
        }

        private System.Collections.IEnumerator RunAgent()
        {
            while (enabled)
            {
                var waitTime = UnityEngine.Random.Range(minUpdateIntervalSeconds, maxUpdateIntervalSeconds);
                yield return new WaitForSeconds(waitTime);
                TryMutateEntry();
            }
        }

        private void TryMutateEntry()
        {
            leaderboard ??= ServiceLocator.Get<ILeaderboardService>() ?? LeaderboardBootstrapper.EnsureService();
            if (leaderboard == null)
            {
                return;
            }

            var entries = leaderboard.GetTopEntries(leaderboard.MaxEntries);
            var candidates = entries
                .Where(e => e != null && !IsProtectedName(e.PlayerName))
                .ToList();

            if (candidates.Count == 0)
            {
                return;
            }

            var entry = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            var deltaMagnitude = UnityEngine.Random.Range(scoreDeltaRange.x, scoreDeltaRange.y + 1);
            var shouldDecrease = UnityEngine.Random.value < decreaseProbability;
            var delta = shouldDecrease ? -deltaMagnitude : deltaMagnitude;
            var newScore = Mathf.Max(0, entry.Score + delta);

            entry.Score = newScore;
            entry.AchievedAt = DateTime.UtcNow;

            leaderboard.Save();
        }

        private bool IsProtectedName(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
            {
                return true;
            }

            var normalized = playerName.Trim();
            foreach (var protectedName in protectedNames)
            {
                if (string.IsNullOrWhiteSpace(protectedName))
                {
                    continue;
                }

                if (string.Equals(normalized, protectedName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
