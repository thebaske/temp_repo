using System;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Events;

namespace GameSystems.PlayFlowStateManagement
{
    public class PlayFlowReactor : MonoBehaviour
    {
        public UnityEvent OnPlayStateEventTrigger, OnWrongPlaystateEventTrigger;
        [SerializeField] private PlayState[] TargetPlayState;
        
        [SerializeField] private PlayFlowManagement playFlow;
        
        private void OnEnable()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            playFlow = obj;
            playFlow.OnPlayStateChanged += HandlePlayStateChanged;
            HandlePlayStateChanged(playFlow.CurrentPlayState);
        }

        private void HandlePlayStateChanged(PlayState ps)
        {
            bool matched = false;
            for (int i = 0; i < TargetPlayState.Length; i++)
            {
                if (ps == TargetPlayState[i])
                {
                    matched = true;
                }
            }
            if (matched)
            {
                OnPlayStateEventTrigger?.Invoke();
            }
            else
            {
                OnWrongPlaystateEventTrigger?.Invoke();
            }
        }
    }
}
