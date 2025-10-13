using System.Collections.Generic;

namespace SHS.HyperCore.Leaderboards
{
    public interface ILeaderboardService
    {
        int MaxEntries { get; }
        IReadOnlyList<LeaderboardEntry> Entries { get; }
        bool TryAddScore(int score, string playerName = null);
        IReadOnlyList<LeaderboardEntry> GetTopEntries(int count);
        void Clear();
        void Load();
        void Save();
    }
}
