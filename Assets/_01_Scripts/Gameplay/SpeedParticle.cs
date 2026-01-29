using System;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedParticle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ParticleSystem speedParticle;
        
        [Header("Speed Mapping")]
        [SerializeField] private float minSpeed;
        [SerializeField] private float maxSpeed;

        [Header("Emission Mapping")]
        [SerializeField] private float minRate;
        [SerializeField] private float maxRate;
        
        private ParticleSystem.EmissionModule _particleEmission;
        private Projectile _projectile;
        
        private void Start()
        {
            _particleEmission = speedParticle.emission;
            _projectile = Projectile.Instance;
            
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
            float t = Mathf.InverseLerp(minSpeed, maxSpeed, speed);

            // Map to emission range
            float rate = Mathf.Lerp(minRate, maxRate, t);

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
