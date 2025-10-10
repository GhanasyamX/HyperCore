using System;
using System.Collections.Generic;
using SHS.HyperCore.DI;
using SHS.HyperCore.Runtime.Utils;
using SHS.HyperCore.Session.Game;
using SHS.HyperCore.Session.Game.Utils;
using SHS.HyperCore.Session.UI;
using SHS.HyperCore.Views;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public abstract class MenuBase<T> : HyperMonoBase, IMainUI where T : GameContext, new()
{

    private UnityAction<UIButtonType> buttonListeners;
    protected T gameContext;
    protected IGameStateLoopManager gameStateLoopManager;

    protected override void Awake()
    {
        ServiceLocator.Register<IMainUI>(this);
    }

    protected override void Start()
    {
        DependencyInjector.InjectDependencies(this);
    }

    public void ListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners += onButtonPressed;
    }

    protected void ProcessButtonClick(UIButtonType buttonType)
    {
        buttonListeners?.Invoke(buttonType);
    }

    public void UnListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners -= onButtonPressed;
    }

    public void SetGameState(GameLoopState state, Action<GameLoopState> onProcessed = null)
    {
        ResetMenu();
        switch (state)
        {
            case GameLoopState.ReadyToStart:
                SetForGameReadyToStart();
                 onProcessed?.Invoke(state);
                 break;
            case GameLoopState.InGame:
                SetForInGame();
                 onProcessed?.Invoke(state);
                break;
            case GameLoopState.Paused:
                SetForPaused();
                 onProcessed?.Invoke(state);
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

    protected abstract void SetForGameReadyToStart();

    protected abstract void SetForInGame();

    protected abstract void SetForPaused();

    protected abstract void ShowQuitResultScreen(Action<GameLoopState> onProcessed);

    protected abstract void ShowLoseResultScreen(Action<GameLoopState> onProcessed);

    protected abstract void ShowWinResultScreen(Action<GameLoopState> onProcessed);

    protected abstract void ResetMenu();

    public void SetGameContext(GameContext context)
    {
        gameContext = context as T;
        if (gameContext == null)
        {
            Debug.LogError("Invalid game context provided to MenuBase");
        }
    }

    public void SetStateLoopManager(IGameStateLoopManager manager)
    {
        gameStateLoopManager = manager;
    }
}