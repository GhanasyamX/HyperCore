using SHS.HyperCore.DI;
using SHS.HyperCore.Leaderboards;
using UnityEngine;

namespace SHS.HyperCore.Session
{
    public class InitManager : MonoBehaviour
    {
        [SerializeField]
        private DependencyVerifier dependencyVerifier;
       [Inject] private ISessionFlowHelper sessionFlowHelper;

        void Awake()
        {
            LeaderboardBootstrapper.EnsureService();
            dependencyVerifier.ListenAllDependencyReady(OnDependenciesReady);
            
        }

        private void OnDependenciesReady()
        {
            DependencyInjector.InjectDependencies(this);
            Debug.Log("All dependencies are ready. SessionManager is now operational.");
            sessionFlowHelper.RegisterStateChangeListener(OnSessionStateChanged);
            sessionFlowHelper.LoadState(SessionFlowState.MenuScreen);
            // Proceed with session initialization or other logic
        }

        private void OnSessionStateChanged(SessionFlowState newState)
        {
            Debug.Log($"Session state changed to: {newState}");
        }

        void OnDestroy()
        {
            sessionFlowHelper.UnregisterStateChangeListener(OnSessionStateChanged);
        }
    }
}