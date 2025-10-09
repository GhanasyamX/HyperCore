using System.Collections;
using UnityEngine;
using System;

namespace SHS.HyperCore.Runtime.Utils
{
    public class HyperMonoBase : MonoBehaviour
    {
        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
        }

        protected virtual void OnEnable()
        {
        }

        protected virtual void OnDisable()
        {
        }

        protected virtual void OnDestroy()
        {
        }

        protected void CallAfterDelay(float delay, Action action)
        {
            StartCoroutine(CallAfterDelayCoroutine(delay, action));
        }

        private IEnumerator CallAfterDelayCoroutine(float delay, Action action)
        {
            yield return new WaitForSeconds(delay);
            action?.Invoke();
        }

        protected void CallNextFrame(Action action)
        {
            StartCoroutine(CallNextFrameCoroutine(action));
        }

        private IEnumerator CallNextFrameCoroutine(Action action)
        {
            yield return null;
            action?.Invoke();
        }
    }
}