using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class BoosterButton : MonoBehaviour
    {
        [SerializeField] private GameObject buttonHolder;
        [SerializeField] private PlayState validPlayStates;
        
        private PlayFlowManagement _playFlow;
        private BoosterUpgrade _boosterUpgrade;
        
        private void OnEnable()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            _playFlow = obj;
            _playFlow.OnPlayStateChanged += HandlePlayStateChanged;
            _playFlow.OnPlayerStateChanged += HandlePlayerStateChanged;
            HandlePlayStateChanged(_playFlow.CurrentPlayState);
        }

        private void HandlePlayerStateChanged(PlayerState plyrstte)
        {
            if (plyrstte == PlayerState.Crashed)
            {
                gameObject.SetActive(false);
            }
        }
        private void HandlePlayStateChanged(PlayState ps)
        {
            if ((validPlayStates & ps) == ps)
            {
                if (_boosterUpgrade != null && _boosterUpgrade.CurrentLevel > 0)
                    buttonHolder.SetActive(true);
            }
            else
                buttonHolder.SetActive(false);
        }

        private void Start()
        {
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
        }

        public void Use()
        {
            HapticCaller.Instance.PlayLightHaptic();
            
            _boosterUpgrade.Use();
            buttonHolder.SetActive(false);
        }
    }
}
