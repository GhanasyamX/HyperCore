using System;
using SHS.HyperCore.DI;
using SHS.HyperCore.Session.UI;
using UnityEngine;

namespace SHS.HyperCore.Session.Game
{
    public class GameStateLoopManager : MonoBehaviour
    {
        private GameLoopState gameLoopState = GameLoopState.Undefined;

        [Inject] private IMainUI ui;
        [Inject] private IGameManager gameManager;

        void Start()
        {
            DependencyInjector.InjectDependencies(this);
            if (ui == null)
                Debug.LogError("UI is not injected in GameStateLoopManager");
            SetGameState(GameLoopState.ReadyToStart);
            ui.ListenButton(OnUIButton);
        }

        private void OnUIButton(UIButtonType buttonType)
        {
            switch (buttonType)
            {
                case UIButtonType.Start:
                    SetGameState(GameLoopState.InGame);
                    break;
                case UIButtonType.Pause:
                    SetGameState(GameLoopState.Paused);
                    break;
                case UIButtonType.Resume:
                    SetGameState(GameLoopState.InGame);
                    break;
                case UIButtonType.Quit:
                    SetGameState(GameLoopState.Ended);
                    break;
                case UIButtonType.Retry:
                    SetGameState(GameLoopState.ReadyToStart);
                    break;
                default:
                    Debug.LogWarning($"Unhandled button type: {buttonType}");
                    break;
            }
        }

        private void SetGameState(GameLoopState newState)
        {
            if (gameLoopState != newState)
            {
                gameLoopState = newState;
                ui.SetGameState(gameLoopState);

                if (newState == GameLoopState.Ended)
                {
                    Debug.Log("Ending game, transitioning to ReadyToStart after processing");
                    gameManager.SetGameState(GameLoopState.Ended, OnGameManagerProcessDone);
                }
                else gameManager.SetGameState(gameLoopState);
            }

        }

        private void OnGameManagerProcessDone(GameLoopState state)
        {
            Debug.Log($"GameManager processed state: {state}");
            if (state == GameLoopState.Ended)
            {
                Debug.Log("Resetting to ReadyToStart state");
                SetGameState(GameLoopState.ReadyToStart);
            }
        }
       
    }

    public enum GameLoopState
    {
        Undefined,
        ReadyToStart,
        InGame,
        Paused,
        Restarting,
        Ended
    }
}