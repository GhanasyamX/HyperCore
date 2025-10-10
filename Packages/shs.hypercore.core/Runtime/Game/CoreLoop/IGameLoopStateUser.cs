using System;

namespace SHS.HyperCore.Session.Game
{
    public interface IGameLoopStateUser
    {
        void SetGameState(GameLoopState newState, Action<GameLoopState> onProcessed = null);
        void SetGameContext(GameContext context);
        void SetStateLoopManager(IGameStateLoopManager manager);
    }
}