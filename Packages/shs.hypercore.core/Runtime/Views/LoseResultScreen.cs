using System;
using UnityEngine;
using UnityEngine.UI;

namespace SHS.HyperCore.Views
{
    /// <summary>
    /// Result screen for lose state that supports revive button handling.
    /// </summary>
    public class LoseResultScreen : ResultScreen
    {
        [SerializeField] private Button reviveButton;

        public void SetReviveButton(bool canRevive, Action reviveCallback)
        {
            reviveButton.gameObject.SetActive(canRevive);
            reviveButton.onClick.RemoveAllListeners();

            if (canRevive)
            {
                reviveButton.onClick.AddListener(() =>
                {
                    reviveCallback?.Invoke();
                    Hide();
                });
            }
        }
    }
}
