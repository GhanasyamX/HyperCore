using System;
using SHS.HyperCore.Session.Game;
using UnityEngine;
using UnityEngine.Events;

namespace SHS.HyperCore.Session.UI
{
    public interface IMainUI:IGameLoopStateUser
    {
        void ListenButton(UnityAction<UIButtonType> onButtonPressed);
        void UnListenButton(UnityAction<UIButtonType> onButtonPressed);
    }
}