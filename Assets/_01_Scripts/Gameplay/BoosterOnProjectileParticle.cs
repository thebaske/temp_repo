using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterOnProjectileParticle : MonoBehaviour
    {
        [SerializeField] private ParticleSystem boosterParticle;
        private ParticleSystem.EmissionModule _boosterParticleEmission;
        
        private BoosterUpgrade _boosterUpgrade;

        private void Start()
        {
            _boosterParticleEmission = boosterParticle.emission;
            _boosterParticleEmission.enabled = false;
            
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            _boosterUpgrade.UsingBoosterEvent += UsingBoosterEvent;
        }

        private void OnDisable()
        {
            _boosterUpgrade.UsingBoosterEvent -= UsingBoosterEvent;
        }

        private void UsingBoosterEvent(bool state)
        {
            _boosterParticleEmission.enabled = state;
        }
    }
}
