using System;
using System.Collections.Generic;
using UnityEngine;

namespace SHS.HyperCore.Leaderboards
{
    /// <summary>
    /// Container class to make leaderboard entries serializable with JsonUtility.
    /// </summary>
    [Serializable]
    public class LeaderboardData
    {
        [SerializeField] private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

        public List<LeaderboardEntry> Entries => entries;
    }
}
