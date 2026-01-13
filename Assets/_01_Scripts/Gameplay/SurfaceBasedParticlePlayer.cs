using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SurfaceBasedParticlePlayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private ParticleSystem waterSurfaceParticleLeft;
        [SerializeField] private ParticleSystem waterSurfaceParticleRight;
        
        private ParticleSystem.EmissionModule _emission1;
        private ParticleSystem.EmissionModule _emission2;
        
        private void Start()
        {
            _emission1 = waterSurfaceParticleLeft.emission;
            _emission2 = waterSurfaceParticleRight.emission;
            waterSurfaceParticleLeft.Play();
            waterSurfaceParticleRight.Play();
            _emission1.enabled = false;
            _emission2.enabled = false;
            
            Projectile.Instance.OnCrashed += OnCrashed;
            groundRaycaster.OnSurfaceChanged += OnSurfaceChanged;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashed -= OnCrashed;
            groundRaycaster.OnSurfaceChanged -= OnSurfaceChanged;
        }

        private void OnCrashed()
        {
            PlaySideWaterParticles(false);
        }

        private void OnSurfaceChanged(SurfaceTypes surfaceType)
        {
            if (surfaceType == SurfaceTypes.Water)
                HandleWaterEnter();
            else
                HandleWaterExit();
        }

        private void HandleWaterEnter()
        {
            PlaySideWaterParticles(true);
        }

        private void HandleWaterExit()
        {
            PlaySideWaterParticles(false);
        }
        
        private void PlaySideWaterParticles(bool active)
        {
            _emission1.enabled = active;
            _emission2.enabled = active;
        }
    }
}
