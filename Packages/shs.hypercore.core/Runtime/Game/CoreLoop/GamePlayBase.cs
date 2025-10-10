using System;
using SHS.HyperCore.DI;
using SHS.HyperCore.Runtime.Utils;
using SHS.HyperCore.Session.Game;
using UnityEngine;

namespace SHS.HyperCore.Game.CoreLoop
{
    public abstract class GamePlayBase<T> : HyperMonoBase,IGameManager where T : GameContext ,new()
    {
        protected T gameContext;
        protected GameLoopState gameLoopState = GameLoopState.Undefined;
        // private bool isNewGame = true;
        // private bool isGameRunning => gameLoopState == GameLoopState.InGame;
        // private int playerScore => gameContext != null ? gameContext.score : 0;
        // private float gameTime = 0f;
        private IGameStateLoopManager stateLoopManager;
        protected override void Awake()
        {
            ServiceLocator.Register<IGameManager>(this);
        }

        protected override void Start()
        {
            DependencyInjector.InjectDependencies(this);
            base.Start();
        }

        private void OnStateChange(GameLoopState newState, Action<GameLoopState> onProcessed = null)
        {
            switch (newState)
            {
                case GameLoopState.ReadyToStart:
                    ResetForNewGame(onProcessed);
                    break;
                case GameLoopState.InGame:
                    TransitionToGamePlay();
                    break;
                case GameLoopState.Paused:
                    PauseGame(onProcessed);
                    break;
                case GameLoopState.Ended_Quit:
                    OnGameEnd(onProcessed);
                    break;

                default:
                    Debug.LogWarning($"Unhandled game state: {newState}");
                    break;
            }
        }

        protected abstract void TransitionToGamePlay();
        protected abstract void PauseGame(Action<GameLoopState> onProcessed = null);
        protected virtual void OnGameEnd(Action<GameLoopState> onProcessed = null) { onProcessed?.Invoke(GameLoopState.Ended_Quit); }
        protected abstract void ResetForNewGame(Action<GameLoopState> onProcessed = null);
        protected abstract void GameLoop();

        protected void OnGameLost()
        {
            stateLoopManager.OnGameLost();
        }

        protected void OnGameWon()
        {
            stateLoopManager.OnGameWon();
        }

        public GameContext GetGameContextModel()
        {
            return new T();
        }

        public abstract bool CanRevive();

        public abstract void MakeReadyForRevive(Action onComplete);

        
        public void SetGameState(GameLoopState newState, Action<GameLoopState> onProcessed = null)
        {
            gameLoopState = newState;
            OnStateChange(newState, onProcessed);
        }

        public void SetGameContext(GameContext context)
        {
            gameContext = context as T;
            if(gameContext == null)
            {
                Debug.LogError($"Invalid game context type. Expected {typeof(T)}, but got {context.GetType()}");
            }
        }

        public void SetStateLoopManager(IGameStateLoopManager manager)
        {
           stateLoopManager = manager;
        }
    }
}