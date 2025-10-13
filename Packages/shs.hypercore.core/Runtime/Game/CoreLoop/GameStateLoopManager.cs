using System;
using SHS.HyperCore.DI;
using SHS.HyperCore.Game;
using SHS.HyperCore.Leaderboards;
using SHS.HyperCore.Session.UI;
using UnityEngine;

namespace SHS.HyperCore.Session.Game
{
    public class GameStateLoopManager : MonoBehaviour,IGameStateLoopManager
    {
        private GameLoopState gameLoopState = GameLoopState.Undefined;
        private GameContext context;

        [Inject] private IMainUI ui;
        [Inject] private IGameManager gameManager;
        [Inject] private IReviveHelper reviveHelper;
        [Inject] private ILeaderboardService leaderboard;

        void Awake()
        {
            ServiceLocator.Register<IGameStateLoopManager>(this);
        }

        void Start()
        {
            DependencyInjector.InjectDependencies(this);
            WireDependencies();
        }

        private void WireDependencies()
        {
             if (ui == null || gameManager == null || reviveHelper == null)
                Debug.LogError("One or more dependencies are not injected in GameStateLoopManager");
            leaderboard ??= LeaderboardBootstrapper.EnsureService();
            gameManager.SetStateLoopManager(this);
            ui.SetStateLoopManager(this);
            SetGameState(GameLoopState.ReadyToStart);
            ui.ListenButton(OnUIButton);
            context = gameManager.GetGameContextModel();
            ui.SetGameContext(context);
            gameManager.SetGameContext(context);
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
                    SetGameState(GameLoopState.Ended_Quit);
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
                if (newState == GameLoopState.Ended_Quit)
                {
                    ui.SetGameState(gameLoopState,OnGameManagerProcessDone);
                    gameManager.SetGameState(GameLoopState.Ended_Quit);
                }
                else if (newState == GameLoopState.Ended_Win)
                {
                    UpdateContextForResult(newState);
                    ui.SetGameState(gameLoopState,OnGameManagerProcessDone);
                    gameManager.SetGameState(gameLoopState);
                }
                else if (newState == GameLoopState.Ended_Lose)
                {
                    UpdateContextForResult(newState);
                    ui.SetGameState(gameLoopState,OnGameManagerProcessDone);
                    gameManager.SetGameState(gameLoopState);
                }
                else
                {
                    ui.SetGameState(gameLoopState,OnGameManagerProcessDone);
                    gameManager.SetGameState(gameLoopState);
                }
            }

        }

        private void UpdateContextForResult(GameLoopState endState)
        {
            if (context == null)
            {
                return;
            }

            var service = leaderboard ?? LeaderboardBootstrapper.EnsureService();
            var isHighScore = service?.TryAddScore(context.score) ?? false;

            if (context is DummyGameContext dummyContext)
            {
                dummyContext.hasWon = endState == GameLoopState.Ended_Win;
                dummyContext.isNewHighScore = isHighScore;
            }
        }

        private void OnGameManagerProcessDone(GameLoopState state)
        {
            Debug.Log($"GameManager processed state: {state}");
            if (state == GameLoopState.Ended_Quit)
            {
                Debug.Log("Resetting to ReadyToStart state");
                SetGameState(GameLoopState.ReadyToStart);
            }
            else if (state == GameLoopState.Ended_Win)
            {
                SetGameState(GameLoopState.ReadyToStart);
            }
            else if (state == GameLoopState.Ended_Lose)
            {
                SetGameState(GameLoopState.ReadyToStart);
            }
            else if (state == GameLoopState.ChoseToRevive)
            {
                reviveHelper.UseRevive((success) =>
                {
                    if (success)
                    {
                        gameManager.MakeReadyForRevive(() =>
                        {
                            SetGameState(GameLoopState.InGame);
                        });
                    }
                    else
                    {
                        SetGameState(GameLoopState.ReadyToStart);
                    }
                });
            }
        }

        public void OnGameWon()
        {
            SetGameState(GameLoopState.Ended_Win);
        }

        public void OnGameLost()
        {
            SetGameState(GameLoopState.Ended_Lose);
        }

        public bool CanUseRevive()
        {
           return gameManager.CanRevive();
        }
    }

    public interface IGameStateLoopManager
    {
        void OnGameWon();
        void OnGameLost();
        bool CanUseRevive();
    }

    public enum GameLoopState
    {
        Undefined,
        ReadyToStart,
        InGame,
        Paused,
        Restarting,
        Ended_Quit,
        Ended_Win,
        Ended_Lose,
        ChoseToRevive
    }
}
