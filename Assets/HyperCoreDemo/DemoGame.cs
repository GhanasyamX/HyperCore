using System;
using System.Collections;
using SHS.HyperCore.DI;
using SHS.HyperCore.Game.CoreLoop;
using SHS.HyperCore.Runtime.Sensories;
using UnityEngine;

namespace SHS.HyperCore.Session.Game
{
    public class DemoGame : GamePlayBase<DummyGameContext>
    {
        private bool isNewGame = true;
        private bool isGameRunning => gameLoopState == GameLoopState.InGame;
        private int playerScore => gameContext != null ? gameContext.score : 0;
        private float gameTime = 0f;
        [Inject] ISfxManager sfxManager;
       

        protected override void TransitionToGamePlay()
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
       
        protected override void GameLoop()
        {
            gameTime += Time.deltaTime;
            if (gameTime >= 1f)
            {
                gameContext.score++;
                gameTime = 0f;
                Debug.Log($"Score: {playerScore}");
            }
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
                OnGameLost();
            }
            //win on w
            if (Input.GetKeyDown(KeyCode.W))
            {
                OnGameWon();
            }

            if (Input.GetKeyDown(KeyCode.P))
            {
                sfxManager.PlaySfx("1");
            }
            
        }

        public override void MakeReadyForRevive(Action onComplete)
        {
            Debug.Log("Preparing for Revive...");
            onComplete?.Invoke();
        }

        protected override void PauseGame(Action<GameLoopState> onProcessed = null)
        {
            Debug.Log("Game Paused");
            onProcessed?.Invoke(GameLoopState.Paused);
        }

        protected override void ResetForNewGame(Action<GameLoopState> onProcessed = null)
        {
            gameTime = 0;
            isNewGame = true;
            gameContext?.ResetForNewGame();
        }

        public override bool CanRevive()
        {
            return true;
        }
    }
}
