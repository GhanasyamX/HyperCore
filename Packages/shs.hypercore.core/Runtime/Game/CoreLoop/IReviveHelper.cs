using System;

namespace SHS.HyperCore.Game
{
    public interface IReviveHelper
    {
        bool CanUseRevive();
        void UseRevive(Action<bool> onComplete);
    }
}