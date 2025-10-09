using System;
using System.Collections;
using SHS.HyperCore.DI;
using UnityEngine;

namespace SHS.HyperCore.Session.Game
{
    public class DemoGame : MonoBehaviour, IGameManager
    {
        private GameLoopState gameLoopState = GameLoopState.Undefined;
        private bool isNewGame = true;
        private bool isGameRunning => gameLoopState == GameLoopState.InGame;
        private int playerScore => gameContext != null ? gameContext.score : 0;
        private float gameTime = 0f;
        private GameContext gameContext;
        [Inject] private IGameStateLoopManager stateLoopManager;
        void Awake()
        {
            ServiceLocator.Register<IGameManager>(this);
        }

        void Start()
        {
            DependencyInjector.InjectDependencies(this);
        }

        public void SetGameState(GameLoopState newState, Action<GameLoopState> onProcessed = null)
        {
            gameLoopState = newState;
            OnStateChange(newState, onProcessed);
        }

        private void OnStateChange(GameLoopState newState, Action<GameLoopState> onProcessed = null)
        {
            switch (newState)
            {
                case GameLoopState.ReadyToStart:
                    ResetForNewGame();
                    onProcessed?.Invoke(newState);
                    break;
                case GameLoopState.InGame:
                    TransitionToGamePlay();
                    onProcessed?.Invoke(newState);
                    break;
                case GameLoopState.Paused:
                    onProcessed?.Invoke(newState);
                    break;
                case GameLoopState.Ended_Quit:
                    OnGameQuit(onProcessed);
                    break;

                default:
                    Debug.LogWarning($"Unhandled game state: {newState}");
                    break;
            }
        }

        private void TransitionToGamePlay()
        {
            if (!isNewGame) ResumeGame();
            else {
                StartNewGame();}
        }

        private void StartNewGame()
        {
            ResetForNewGame();
            isNewGame = false;
            Debug.Log("Starting New Game");
        }

        private void ResumeGame()
        {
            Debug.Log("Resuming Game");
        }

        private void OnGameQuit(Action<GameLoopState> onProcessed)
        {
            Debug.Log("Game Over");
            StartCoroutine(ShowResultsRoutine(() => onProcessed?.Invoke(GameLoopState.Ended_Quit)));
        }

        private IEnumerator ShowResultsRoutine(Action onComplete)
        {
            Debug.Log("Calculating Results...");
            ShowResults();
            yield return new WaitForSeconds(2f);
            Debug.Log("Results Shown");
            onComplete?.Invoke();
        }

        private void ShowResults()
        {
            Debug.Log("Showing Results");
        }


        private void GameLoop()
        {
            gameTime += Time.deltaTime;
            if (gameTime >= 1f)
            {
                gameContext.score++;
                gameTime = 0f;
                Debug.Log($"Score: {playerScore}");
            }
        }

        private void ResetForNewGame()
        {
            gameTime = 0;
            isNewGame = true;
            gameContext?.ResetForNewGame();
        }

        void Update()
        {
            if (isGameRunning)
            {
                GameLoop();
            }
            //lose on q
            if (Input.GetKeyDown(KeyCode.Q))
            {
                stateLoopManager.OnGameLost();
            }
            //win on w
            if (Input.GetKeyDown(KeyCode.W))
            {
                stateLoopManager.OnGameWon();
            }
        }

        public void SetGameContext(GameContext context)
        {
            gameContext = context;
        }

        public GameContext GetGameContextModel()
        {
            return new DummyGameContext();
        }

        public bool CanRevive()
        {
            return true;
        }

        public void MakeReadyForRevive(Action onComplete)
        {
            Debug.Log("Preparing for Revive...");
            onComplete?.Invoke();
        }
    }
}
