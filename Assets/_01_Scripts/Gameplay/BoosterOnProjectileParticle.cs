using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterOnProjectileParticle : MonoBehaviour
    {
        [SerializeField] private ParticleSystem boosterParticle;
        [SerializeField] private float delayWhenActivatingFromGround;
        private ParticleSystem.EmissionModule _boosterParticleEmission;
        
        private BoosterUpgrade _boosterUpgrade;
        private GroundRaycaster _groundRaycaster;

        private void Start()
        {
            _boosterParticleEmission = boosterParticle.emission;
            _boosterParticleEmission.enabled = false;
            
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            _boosterUpgrade.UsingBoosterEvent += UsingBoosterEvent;
            
            InjectorMaster.GetDependency<GroundRaycaster>(InjectGroundRaycaster);
        }

        private void InjectGroundRaycaster(GroundRaycaster obj)
        {
            _groundRaycaster = obj;
        }

        private void OnDisable()
        {
            _boosterUpgrade.UsingBoosterEvent -= UsingBoosterEvent;
        }

        private void UsingBoosterEvent(bool state)
        {
            if (state)
            {
                if (_groundRaycaster.IsGrounded)
                {
                    DOVirtual.DelayedCall(delayWhenActivatingFromGround, () =>
                    {
                        _boosterParticleEmission.enabled = true;
                    });
                }
                else
                    _boosterParticleEmission.enabled = true;
            }
            else
                _boosterParticleEmission.enabled = false;
            
        }
    }
}
