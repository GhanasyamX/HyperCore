using System;
using UnityEngine;

namespace SHS.HyperCore.Leaderboards
{
    /// <summary>
    /// Serializable score entry for the in-game leaderboard.
    /// </summary>
    [Serializable]
    public class LeaderboardEntry
    {
        [SerializeField] private string playerName;
        [SerializeField] private int score;
        [SerializeField] private long achievedAtTicks;

        public string PlayerName
        {
            get => string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName;
            set => playerName = value ?? string.Empty;
        }

        public int Score
        {
            get => score;
            set => score = Mathf.Max(0, value);
        }

        /// <summary>
        /// Stored as ticks so Unity's JsonUtility can serialize it.
        /// </summary>
        public DateTime AchievedAt
        {
            get => achievedAtTicks > 0 ? new DateTime(achievedAtTicks, DateTimeKind.Utc) : DateTime.MinValue;
            set => achievedAtTicks = value.Kind == DateTimeKind.Utc ? value.Ticks : value.ToUniversalTime().Ticks;
        }
    }
}
