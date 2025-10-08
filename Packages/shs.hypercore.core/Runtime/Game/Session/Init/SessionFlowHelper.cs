using System;
using SHS.HyperCore.DI;
using UnityEngine;
using UnityEngine.Events;

namespace SHS.HyperCore.Session
{
    public abstract class SessionFlowHelper : MonoBehaviour, ISessionFlowHelper
    {
        public SessionFlowState currentState { get; private set; } = SessionFlowState.Undefined;
        private Action<SessionFlowState> onStateChanged;
        private SessionFlowState stateToLoad= SessionFlowState.Undefined;
        public abstract void LoadMenu(Action onComplete);
        public abstract void LoadGamePlay(Action onComplete);
        public abstract void LoadResults(Action onComplete);

        protected virtual void Awake()
        {
            ServiceLocator.Register<ISessionFlowHelper>(this);
        }
        public void LoadState(SessionFlowState state)
        {
            if(stateToLoad == state)
                throw new InvalidOperationException($"Already at state, flow error {state}");
            if(stateToLoad!= SessionFlowState.Undefined)
                throw new InvalidOperationException($"Already transitioning to state {stateToLoad}, flow error {state}");
            stateToLoad = state;
            switch (state)
            {
                case SessionFlowState.MenuScreen:
                    LoadMenu(OnLoadComplete);
                    break;
                case SessionFlowState.GamePlayScreen:
                    LoadGamePlay(OnLoadComplete);
                    break;
                case SessionFlowState.ResultsScreen:
                    LoadResults(OnLoadComplete);
                    break;
                case SessionFlowState.Initializing:
                case SessionFlowState.Undefined:
                default:
                    // No specific action for these states
                    break;
            }
        }

        private void OnLoadComplete()
        {
            currentState = stateToLoad;
            onStateChanged?.Invoke(currentState);
        }

        public void RegisterStateChangeListener(Action<SessionFlowState> listener)
        {
            onStateChanged += listener;
        }
        
        public void UnregisterStateChangeListener(Action<SessionFlowState> listener)
        {
            onStateChanged -= listener;
        }
    }
    
   

    public interface ISessionFlowHelper
    {
        SessionFlowState currentState { get; }
        void LoadState(SessionFlowState state);
        public void RegisterStateChangeListener(Action<SessionFlowState> listener);
        public void UnregisterStateChangeListener(Action<SessionFlowState> listener);

    }

    public enum SessionFlowState
    {
        Undefined,
        Initializing,
        MenuScreen,
        GamePlayScreen,
        ResultsScreen
    }
}