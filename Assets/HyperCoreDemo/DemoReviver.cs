using System;
using System.Collections;
using SHS.HyperCore.DI;
using SHS.HyperCore.Game;
using UnityEngine;

namespace SHS.HyperCore.Session.Game
{
    /// <summary>
    /// Demo implementation that pretends to revive the player after a short delay.
    /// </summary>
    public class DemoReviver : MonoBehaviour, IReviveHelper
    {
        [SerializeField] private float reviveDelaySeconds = 2f;
        [SerializeField] private int maxRevives = 1;

        private int revivesUsed;
        private bool isReviving;

        private void Awake()
        {
            ServiceLocator.Register<IReviveHelper>(this);
        }

        public bool CanUseRevive()
        {
            return !isReviving && revivesUsed < maxRevives;
        }

        public void UseRevive(Action<bool> onComplete)
        {
            if (!CanUseRevive())
            {
                onComplete?.Invoke(false);
                return;
            }

            StartCoroutine(ExecuteRevive(onComplete));
        }

        private IEnumerator ExecuteRevive(Action<bool> onComplete)
        {
            isReviving = true;
            yield return new WaitForSeconds(reviveDelaySeconds);

            revivesUsed++;
            isReviving = false;

            onComplete?.Invoke(true);
        }
    }
}
