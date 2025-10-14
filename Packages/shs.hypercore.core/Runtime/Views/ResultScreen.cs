using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SHS.HyperCore.Game;
using SHS.HyperCore.Leaderboards;
using SHS.HyperCore.Session.Game;
using SHS.HyperCore.Session.Game.Utils;
using SHS.HyperCore.UIComponents;
using TMPro;
using UnityEngine;

namespace SHS.HyperCore.Views
{
    /// <summary>
    /// A result screen view that displays the outcome of a game session.
    /// </summary>
    public class ResultScreen : PopupWithConfirm
    {
        [SerializeField] private TMP_Text resultText;

        [SerializeField] private LeaderboardView leaderboardView;
        [SerializeField] private GameObject leaderboardTitle;
        [SerializeField] private TMP_Text leaderboardEntries;

        public void ShowResult(DummyGameContext context)
        {
            if (resultText == null || context == null)
            {
                return;
            }

            if (context.isNewHighScore)
            {
                resultText.text = $"New High Score!\nScore : {context.score}";
            }
            else
            {
                resultText.text = $"Score : {context.score}";
            }
        }

        public void ShowLeaderboard(IReadOnlyList<LeaderboardEntry> entries)
        {
            // if (leaderboardEntries == null)
            // {
            //     return;
            // }

            // var hasEntries = entries != null && entries.Count > 0;

            // if (leaderboardTitle != null)
            // {
            //     leaderboardTitle.gameObject.SetActive(hasEntries);
            // }

            // leaderboardEntries.gameObject.SetActive(true);

            // if (!hasEntries)
            // {
            //     leaderboardEntries.text = "No scores yet.";
            //     return;
            // }

            // var builder = new StringBuilder(entries.Count * 24);
            // for (var i = 0; i < entries.Count; i++)
            // {
            //     var entry = entries[i];
            //     if (entry == null)
            //     {
            //         continue;
            //     }

            //     builder.Append(i + 1)
            //         .Append(". ")
            //         .Append(entry.PlayerName)
            //         .Append(" - ")
            //         .Append(entry.Score);

            //     var achievedAt = entry.AchievedAt;
            //     if (achievedAt > DateTime.MinValue && achievedAt < DateTime.MaxValue)
            //     {
            //         builder.Append(" (")
            //             .Append(achievedAt.ToLocalTime().ToString("g", CultureInfo.CurrentCulture))
            //             .Append(')');
            //     }

            //     if (i < entries.Count - 1)
            //     {
            //         builder.AppendLine();
            //     }
            // }

            // leaderboardEntries.text = builder.ToString();

            if(entries==null || entries.Count==0)
            return;
          leaderboardView.UpdateLeaderboard(entries);
          leaderboardView.Show();

        }
    }

}
