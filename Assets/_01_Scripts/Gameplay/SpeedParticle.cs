using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedParticle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleSystem speedParticle;
        
        private float _minSpeed;
        private float _maxSpeed;
        private float _minRate;
        private float _maxRate;
        private ParticleSystem.EmissionModule _particleEmission;
        private Projectile _projectile;
        private GameplaySettings.GeneralGameplaySettings _generalGameplaySettings;
        
        private void Start()
        {
            _particleEmission = speedParticle.emission;
            
            InjectorMaster.GetDependency<Projectile>(projectile => _projectile = projectile);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _generalGameplaySettings = provider.gameplaySettings.generalGameplaySettings);

            _minSpeed = _generalGameplaySettings.speedParticleMinSpeedThreshold;
            _maxSpeed = _generalGameplaySettings.speedParticleMaxSpeedThreshold;
            _minRate = _generalGameplaySettings.speedParticleMinRate;
            _maxRate = _generalGameplaySettings.speedParticleMaxRate;
            
            _projectile.OnLaunched += OnLaunched;
            _projectile.OnCrashed += OnCrashed;
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            _projectile.OnLaunched -= OnLaunched;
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

            _particleEmission.rateOverTime = rate;
        }

        private void OnCrashed()
        {
            speedParticle.Stop();
        }

        private void OnLaunched()
        {
            speedParticle.Play();
        }

        private void OnLevelWon()
        {
            speedParticle.Stop();
        }
    }
}
