using System;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Events;

namespace BasicCore.BasicTools.UIScheduling
{
    public class UiOppenable : MonoBehaviour
    {
        [SerializeField] private Canvas myCanvas;
        public UnityAction<UiOppenable> OnStatusChanged;
        [SerializeField] private UIPriority priority;
        public UIPriority Priority => priority;
        private UIScheduler scheduler;
        private void OnEnable()
        {
            TryGetCanvas();
            InjectorMaster.GetDependency<UIScheduler>(InjectUIScheduler);
            
        }

        private void TryGetCanvas()
        {
            if (!transform.TryGetComponent(out myCanvas))
            {
                myCanvas = transform.GetComponentInChildren<Canvas>();
            }
        }
        private void InjectUIScheduler(UIScheduler obj)
        {
            scheduler = obj;
            obj.InjectOppenable(this);
        }

        public bool IsOpen
        {
            get
            {
                if (gameObject.activeInHierarchy)
                {
                    if (myCanvas != null)
                    {
                        return myCanvas.enabled;
                    }

                    return true;
                }

                return false;
            }
        }

        public void RequestOpen()
        {
            scheduler.RequestOpen(this);
        }

        public void CloseMe()
        {
            if (myCanvas != null)
            {
                myCanvas.enabled = false;
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        public void OpenMe()
        {
            if (myCanvas != null)
            {
                myCanvas.enabled = true;
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
    }
}
