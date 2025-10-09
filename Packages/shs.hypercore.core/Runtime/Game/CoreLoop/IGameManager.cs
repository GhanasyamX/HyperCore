using System;
    
namespace SHS.HyperCore.Session.Game
{
    public interface IGameManager : IGameLoopStateUser
    {
        public GameContext GetGameContextModel();
        public bool CanRevive();
        public void MakeReadyForRevive(Action onComplete);
    }
}