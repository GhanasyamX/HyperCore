using System;
using System.Collections.Generic;
using SHS.HyperCore.DI;
using SHS.HyperCore.Session.Game;
using SHS.HyperCore.Session.Game.Utils;
using SHS.HyperCore.Session.UI;
using SHS.HyperCore.Views;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class DemoMenu : MonoBehaviour, IMainUI
{
    [SerializeField] private List<GameButton> buttons;
    [SerializeField] private BasicSettingsView settingsView;
    [SerializeField] private ResultScreen quitResultScreen;
    [SerializeField] private WinResultScreen winResultScreen;
    [SerializeField] private LoseResultScreen loseResultScreen;

    private UnityAction<UIButtonType> buttonListeners;
    private Dictionary<UIButtonType, Button> buttonMap;
    private GameContext gameContext;
    [Inject] private IGameStateLoopManager gameStateLoopManager;

    void Awake()
    {
        ServiceLocator.Register<IMainUI>(this);
        SetupButtons();
    }

    void Start()
    {
        DependencyInjector.InjectDependencies(this);
        buttonMap[UIButtonType.Settings].onClick.AddListener(() => settingsView.Show());
    }

    private void SetupButtons()
    {
        HashSet<GameButton> uniqueButtons = new HashSet<GameButton>(buttons);
        foreach (var button in uniqueButtons)
        {
            button.onClick.AddListener(() => buttonListeners?.Invoke(button.buttonType));
            buttonMap ??= new Dictionary<UIButtonType, Button>();
            if (!buttonMap.ContainsKey(button.buttonType))
                buttonMap.Add(button.buttonType, button);
        }
    }

    public void ListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners += onButtonPressed;
    }

    public void UnListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners -= onButtonPressed;
    }

    public void SetGameState(GameLoopState state, Action<GameLoopState> onProcessed = null)
    {
        TurnOffAllButtons();
        switch (state)
        {
            case GameLoopState.ReadyToStart:
                buttonMap[UIButtonType.Start].gameObject.SetActive(true);
                buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
                break;
            case GameLoopState.InGame:
                buttonMap[UIButtonType.Pause].gameObject.SetActive(true);
                break;
            case GameLoopState.Paused:
                buttonMap[UIButtonType.Resume].gameObject.SetActive(true);
                buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
                buttonMap[UIButtonType.Quit].gameObject.SetActive(true);
                break;
                
            case GameLoopState.Ended_Quit:
                ShowQuitResultScreen(onProcessed);
                break;
            case GameLoopState.Ended_Win:
                ShowWinResultScreen(onProcessed);
                break;
            case GameLoopState.Ended_Lose:
                ShowLoseResultScreen(onProcessed);
                break;
            default:
                Debug.LogWarning($"Unhandled game state: {state}");
                break;
        }
    }

    private void ShowQuitResultScreen(Action<GameLoopState> onProcessed)
    {
        quitResultScreen.Show();
        quitResultScreen.ShowResult(gameContext as DummyGameContext);
        quitResultScreen.ListenOnClose(() =>
        {
            quitResultScreen.RemoveAllListeners();
            onProcessed?.Invoke(GameLoopState.Ended_Quit);
        });
    }

    private void ShowLoseResultScreen(Action<GameLoopState> onProcessed)
    {
        loseResultScreen.Show();
        loseResultScreen.ShowResult(gameContext as DummyGameContext);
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


    private void ShowWinResultScreen(Action<GameLoopState> onProcessed)
    {
        winResultScreen.Show();
        winResultScreen.ShowResult(gameContext as DummyGameContext);
        winResultScreen.ListenOnClose(() =>
        {
            winResultScreen.RemoveAllListeners();
            onProcessed?.Invoke(GameLoopState.Ended_Win);
        });
    }

    private void TurnOffAllButtons()
    {
        foreach (var button in buttonMap.Values)
        {
            button.gameObject.SetActive(false);
        }
    }

    public void SetGameContext(GameContext context)
    {
        gameContext = context;
    }
}