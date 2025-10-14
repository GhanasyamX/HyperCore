using System.Collections.Generic;
using SHS.HyperCore.Leaderboards;
using SHS.HyperCore.UIComponents;
using UnityEngine;

public class LeaderboardView : PopupWithConfirm
{
    [SerializeField] private LeaderboardContent leaderboardContentPrefab;
    private List<LeaderboardContent> leaderboardEntries = new List<LeaderboardContent>();
    [SerializeField] private Transform contentParent;
    [SerializeField] private int maxEntries = 10;

    public void UpdateLeaderboard(IReadOnlyList<LeaderboardEntry> leaderboardData)
    {
        ClearLeaderboard();

        if (leaderboardData == null || leaderboardData.Count == 0)
        {
            return;
        }

        int entriesToShow = Mathf.Min(maxEntries, leaderboardData.Count);
        for (int i = 0; i < entriesToShow; i++)
        {
            var entryData = leaderboardData[i];
            var entryInstance = Instantiate(leaderboardContentPrefab, contentParent);
            entryInstance.SetContent(i + 1, entryData.PlayerName, entryData.Score);
            leaderboardEntries.Add(entryInstance);
        }
    }
    private void ClearLeaderboard()
    {
        foreach (var entry in leaderboardEntries)
        {
            Destroy(entry.gameObject);
        }
        leaderboardEntries.Clear();
    }
}