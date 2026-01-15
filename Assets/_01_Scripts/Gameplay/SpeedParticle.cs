using System;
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
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnCrashed()
        {
            speedParticle.Stop();
        }

        private void OnLaunched()
        {
            speedParticle.Play();
        }
    }
}
