using System;
using System.Collections;
using SHS.HyperCore.Runtime.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SHS.HyperCore.UIComponents
{
    public abstract class BaseView : HyperMonoBase
    {
        [SerializeField] private RectTransform view;
        [SerializeField] private Button closeButton;
        [SerializeField] private Animator anim;
        private Action onClose;
        private bool hasAnim => anim != null;

        protected override void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnCloseButton);
            }
        }

        protected override void Start()
        {
            if (!hasAnim)
            {
                anim = GetComponent<Animator>();
            }
        }

        public void Show(Action onComplete = null)
        {
            DoShowStrategy(() => onComplete?.Invoke());
        }

        public void ShowNextFrame(Action onComplete = null)
        {
          CallAfterDelay(0.1f, () => Show(onComplete));
        }

        public void Hide()
        {
            DoHideStrategy(() => onClose?.Invoke());
        }

        private void OnCloseButton()
        {
            Hide();
        }

        protected virtual void DoHideStrategy(UnityAction onComplete)
        {
            if (hasAnim)
            {
                anim.SetTrigger("Out");
                CallAfterDelay(0.75f, () =>
                {
                    gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
                return;
            }
            gameObject.SetActive(false);
            onComplete?.Invoke();
        }

        protected virtual void DoShowStrategy(UnityAction onComplete)
        {
            Debug.Log("Showing view: " + gameObject.name);
            if (hasAnim)
            {
                anim.SetTrigger("In");
                CallAfterDelay(0.75f, () =>
                {
                    view.gameObject.SetActive(true);
                    onComplete?.Invoke();
                });
                return;
            }
            view.gameObject.SetActive(true);
            onComplete?.Invoke();
        }

        public void ListenOnClose(Action onClose)
        {
            this.onClose = onClose;
        }

        public void RemoveAllListeners()
        {
            onClose = null;
        }
    }

    public class PopupWithConfirm : BaseView
    {
        [SerializeField] private Button confirmButton;
        private Action onConfirm;

        protected override void Awake()
        {
            base.Awake();
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(OnConfirmButton);
            }
        }

        private void OnConfirmButton()
        {
            onConfirm?.Invoke();
            Hide();
        }

        public void ListenOnConfirm(Action onConfirm)
        {
            this.onConfirm = onConfirm;
        }

        public new void RemoveAllListeners()
        {
            base.RemoveAllListeners();
            onConfirm = null;
        }
    }
}