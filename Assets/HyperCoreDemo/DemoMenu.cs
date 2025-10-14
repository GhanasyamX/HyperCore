using System;
using System.Collections.Generic;
using SHS.HyperCore.Session.Game;
using SHS.HyperCore.Session.Game.Utils;
using SHS.HyperCore.Session.UI;
using SHS.HyperCore.Views;
using SHS.HyperCore.Leaderboards;
using SHS.HyperCore.DI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class DemoMenu : MenuBase<DummyGameContext>
{
    [SerializeField] private List<GameButton> buttons;
    [SerializeField] private BasicSettingsView settingsView;
    [SerializeField] private ResultScreen quitResultScreen;
    [SerializeField] private WinResultScreen winResultScreen;
    [SerializeField] private LoseResultScreen loseResultScreen;
    [SerializeField] private int leaderboardDisplayCount = 5;
    [SerializeField] private LeaderboardView leaderboardView;

    private UnityAction<UIButtonType> buttonListeners;
    private Dictionary<UIButtonType, Button> buttonMap;
    [Inject] private ILeaderboardService leaderboardService;

    protected override void Awake()
    {
        base.Awake();
        SetupButtons();
    }

    protected override void Start()
    {
        base.Start();
        buttonMap[UIButtonType.Settings].onClick.AddListener(() => settingsView.Show());
    }

    private void SetupButtons()
    {
        HashSet<GameButton> uniqueButtons = new HashSet<GameButton>(buttons);
        foreach (var button in uniqueButtons)
        {
            button.onClick.AddListener(() => OnButtonClick(button.buttonType));
            buttonMap ??= new Dictionary<UIButtonType, Button>();
            if (!buttonMap.ContainsKey(button.buttonType))
                buttonMap.Add(button.buttonType, button);
        }
    }
    
    private void OnButtonClick(UIButtonType buttonType)
    {
        ProcessButtonClick(buttonType);
    }

    protected override void SetForGameReadyToStart()
    {
        buttonMap[UIButtonType.Start].gameObject.SetActive(true);
        buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
    }

    protected override void SetForInGame()
    {
         buttonMap[UIButtonType.Pause].gameObject.SetActive(true);
    }

    protected override void SetForPaused()
    {
        buttonMap[UIButtonType.Resume].gameObject.SetActive(true);
        buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
        buttonMap[UIButtonType.Quit].gameObject.SetActive(true);
    }

    protected override void ResetMenu()
    {
         foreach (var button in buttonMap.Values)
        {
            button.gameObject.SetActive(false);
        }
    }

    protected override void ShowQuitResultScreen(Action<GameLoopState> onProcessed)
    {
        quitResultScreen.Show();
        DisplayLeaderboard(quitResultScreen);
        quitResultScreen.ListenOnClose(() =>
        {
            quitResultScreen.RemoveAllListeners();
            onProcessed?.Invoke(GameLoopState.Ended_Quit);
        });
    }

    protected override void ShowLoseResultScreen(Action<GameLoopState> onProcessed)
    {
        loseResultScreen.Show();
        loseResultScreen.ShowResult(gameContext);
        DisplayLeaderboard(loseResultScreen);
        if (gameStateLoopManager.CanUseRevive())
        {
            loseResultScreen.SetReviveButton(true, () =>
            {
                loseResultScreen.RemoveAllListeners();
                onProcessed?.Invoke(GameLoopState.ChoseToRevive);
            });

            loseResultScreen.ListenOnClose(() =>
            {
                loseResultScreen.RemoveAllListeners();
                onProcessed?.Invoke(GameLoopState.Ended_Lose);
            });
        }
    }

    protected override void ShowWinResultScreen(Action<GameLoopState> onProcessed)
    {
        winResultScreen.Show();
        winResultScreen.ShowResult(gameContext);
        DisplayLeaderboard(winResultScreen);
        winResultScreen.ListenOnClose(() =>
        {
            winResultScreen.RemoveAllListeners();
            onProcessed?.Invoke(GameLoopState.Ended_Win);
        });
    }

    private void DisplayLeaderboard(ResultScreen screen)
    {
        if (screen == null)
        {
            return;
        }

        var service = leaderboardService ?? LeaderboardBootstrapper.EnsureService();
        if (service == null)
        {
            screen.ShowLeaderboard(null);
            return;
        }

        var count = Mathf.Max(1, leaderboardDisplayCount);
        var entries = service.GetTopEntries(count);
          leaderboardView.UpdateLeaderboard(entries);
          leaderboardView.Show();
    }

}
