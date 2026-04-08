using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Managers;
using AssetKits.ParticleImage;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedParticle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleImage speedParticle;
        
        private float _minSpeed;
        private float _maxSpeed;
        private float _minRate;
        private float _maxRate;
        private Projectile _projectile;
        private GameplaySettings.GeneralGameplaySettings _generalGameplaySettings;
        
        private void Start()
        {
            InjectorMaster.GetDependency<Projectile>(projectile => _projectile = projectile);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _generalGameplaySettings = provider.gameplaySettings.generalGameplaySettings);

            _minSpeed = _generalGameplaySettings.speedParticleMinSpeedThreshold;
            _maxSpeed = _generalGameplaySettings.speedParticleMaxSpeedThreshold;
            _minRate = _generalGameplaySettings.speedParticleMinRate;
            _maxRate = _generalGameplaySettings.speedParticleMaxRate;
            
            _projectile.OnCrashed += OnCrashed;
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }
        
        private void Update()
        {
            float speed = _projectile.ProjectileVelocityMagnitude;

            // Normalize speed (0–1)
            float t = Mathf.InverseLerp(_minSpeed, _maxSpeed, speed);

            // Map to emission range
            float rate = Mathf.Lerp(_minRate, _maxRate, t);

            speedParticle.rateOverTime = rate;
        }

        private void OnCrashed()
        {
            speedParticle.Stop();
        }

        private void OnLevelWon()
        {
            speedParticle.Stop();
        }
    }
}
