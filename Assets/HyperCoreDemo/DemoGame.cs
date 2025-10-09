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
        private int playerScore = 0;
        private float gameTime = 0f;
        void Awake()
        {
            ServiceLocator.Register<IGameManager>(this);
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
                case GameLoopState.Ended:
                    OnGameOver(onProcessed);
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

        private void OnGameOver(Action<GameLoopState> onProcessed)
        {
            Debug.Log("Game Over");
            StartCoroutine(ShowResultsRoutine(() => onProcessed?.Invoke(GameLoopState.Ended)));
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
                playerScore += 1;
                gameTime = 0f;
                Debug.Log($"Score: {playerScore}");
            }
        }

        private void ResetForNewGame()
        {
            playerScore = 0;
            gameTime = 0;
            isNewGame = true;
        }

        void Update()
        {
            if (isGameRunning)
            {
                GameLoop();
            }
        }
    }
}
