using System;
using System.Collections.Generic;
using System.Linq;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace BasicCore.BasicTools.UIScheduling
{
    public enum UIPriority{KeepOpen, Close}
    public class UIScheduler : MonoBehaviour
    {
        [SerializeField] private List<UiOppenable> oppenables = new List<UiOppenable>();
        [SerializeField] private List<UiOppenable> currentlyOppened = new List<UiOppenable>();

        private void OnEnable()
        {
            InjectorMaster.CreateDependency(this);
        }

        public void InjectOppenable(UiOppenable injectMe)
        {
            if (!oppenables.Contains(injectMe))
            {
                oppenables.Add(injectMe);
            }
        }
        public void RequestOpen(UiOppenable uiOppenable)
        {
            currentlyOppened.Clear();
            if (HasOppenElements(out currentlyOppened))
            {
                for (int i = 0; i < currentlyOppened.Count; i++)
                {
                    if (currentlyOppened[i].Priority == UIPriority.Close)
                    {
                        currentlyOppened[i].CloseMe();
                    }
                    else
                    {
                        return;
                    }
                }
            }
            uiOppenable.OpenMe();
        }

        public bool HasOppenElements(out List<UiOppenable> oppenableResult)
        {
            oppenableResult = new List<UiOppenable>();
            for (int i = 0; i < oppenables.Count; i++)
            {
                if (oppenables[i].IsOpen)
                {
                    oppenableResult.Add(oppenables[i]);
                }
            }

            if (oppenableResult.Count > 0)
            {
                return true;
            }

            return false;
        }
    }
}
