using UnityEngine;

namespace SHS.HyperCore.Utils
{
    /// <summary>
    /// Keeps the attached GameObject alive when loading new scenes.
    /// Optionally detaches from any parent so the persistent object lives at the root.
    /// </summary>
    [AddComponentMenu("HyperCore/Utils/Dont Destroy On Load Container")]
    [DisallowMultipleComponent]
    public sealed class DontDestroyOnLoadContainer : MonoBehaviour
    {
        [SerializeField]
        private bool detachFromParent = true;

        private void Awake()
        {
            if (detachFromParent && transform.parent != null)
            {
                transform.SetParent(null, false);
            }

            DontDestroyOnLoad(gameObject);
        }
    }
}
