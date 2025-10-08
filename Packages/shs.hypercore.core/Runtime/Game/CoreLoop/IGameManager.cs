using System;
    
namespace SHS.HyperCore.Session.Game
{ 
    public interface IGameManager
    {
        void SetGameState(GameLoopState newState,Action<GameLoopState> onProcessed = null);
    }
}