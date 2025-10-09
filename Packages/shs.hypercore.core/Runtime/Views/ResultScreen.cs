using System;
using SHS.HyperCore.Game;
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

        public void ShowResult(DummyGameContext context)
        {
            resultText.text = "Score : " + context.score.ToString();
        }
    }

}
