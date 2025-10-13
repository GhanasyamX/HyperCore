using System;
using System.Collections.Generic;
using SHS.HyperCore.Analytics;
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
        [Inject] IAnalytics analytics;
       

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
            TrackEvent("game_start", new Dictionary<string, object>
            {
                { "level_id", "demo" },
                { "time_since_launch", Time.timeSinceLevelLoad }
            });
        }

        private void ResumeGame()
        {
            Debug.Log("Resuming Game");
            TrackEvent("game_resume", new Dictionary<string, object>
            {
                { "time_since_launch", Time.timeSinceLevelLoad }
            });
        }
       
        protected override void GameLoop()
        {
            gameTime += Time.deltaTime;
            if (gameTime >= 1f)
            {
                gameContext.score+=100;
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
                TrackEvent("game_lost", new Dictionary<string, object>
                {
                    { "score", playerScore },
                    { "time_since_launch", Time.timeSinceLevelLoad }
                });
                OnGameLost();
            }
            //win on w
            if (Input.GetKeyDown(KeyCode.W))
            {
                TrackEvent("game_won", new Dictionary<string, object>
                {
                    { "score", playerScore },
                    { "time_since_launch", Time.timeSinceLevelLoad }
                });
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
            TrackEvent("game_paused", new Dictionary<string, object>
            {
                { "time_since_launch", Time.timeSinceLevelLoad }
            });
            onProcessed?.Invoke(GameLoopState.Paused);
        }

        protected override void ResetForNewGame(Action<GameLoopState> onProcessed = null)
        {
            gameTime = 0;
            isNewGame = true;
            gameContext?.ResetForNewGame();
            TrackEvent("game_reset");
        }

        public override bool CanRevive()
        {
            return true;
        }

        private void TrackEvent(string eventName, IReadOnlyDictionary<string, object> properties = null)
        {
            analytics?.SendEvent(eventName, properties);
        }
    }
}
