using System;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedParticle : MonoBehaviour
    {
        [SerializeField] private ParticleSystem speedParticle;

        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashed += OnCrashed;
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashed -= OnCrashed;
            GameManager.Instance.OnLevelWon -= OnLevelWon;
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
