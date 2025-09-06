using PTP.Core;
using UnityEngine;

namespace PTP.UI
{
    public abstract class BaseWindow : MonoBehaviour, IWindow
    {
        public void Show()
        {
            gameObject.SetActive(true);
            OnShow();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            OnHide();
        }

        protected virtual void OnShow()
        {
        }

        protected virtual void OnHide()
        {
        }
    }
}