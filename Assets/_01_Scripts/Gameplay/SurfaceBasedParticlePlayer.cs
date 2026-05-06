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
        [SerializeField] private TrailRenderer waterSurfaceTrail;
        [SerializeField] private ParticleSystem sandDustParticle;
        [SerializeField] private ParticleSystem landingSplash;
        private ParticleSystem.EmissionModule _emission1;
        private ParticleSystem.EmissionModule _emission2;
        private ParticleSystem.EmissionModule _sandDustEmission;
        private ParticleSystem.EmissionModule _landingSplashEmission;

        private bool _hasCrashed;
        
        private void Start()
        {
            _emission1 = waterSurfaceParticleLeft.emission;
            _emission2 = waterSurfaceParticleRight.emission;
            _landingSplashEmission = landingSplash.emission;
            waterSurfaceParticleLeft.Play();
            waterSurfaceParticleRight.Play();
            _emission1.enabled = false;
            _emission2.enabled = false;
            
            waterSurfaceTrail.emitting = false;
            
            _sandDustEmission = sandDustParticle.emission;
            sandDustParticle.Play();
            _sandDustEmission.enabled = false;
            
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
            _hasCrashed = true;
            
            PlaySideWaterParticles(false);
            PlaySandDustParticles(false);
        }

        private void OnSurfaceChanged(SurfaceTypes surfaceType)
        {
            if (surfaceType == SurfaceTypes.Water)
            {
                HandleWaterEnter();
                HandleSandDustExit();
            }
            else if (surfaceType == SurfaceTypes.Sand)
            {
                HandleSandDustEnter();
                HandleWaterExit();
            }
            else
            {
                HandleWaterExit();
                HandleSandDustExit();
            }
        }

        private void HandleWaterEnter()
        {
            landingSplash.Play();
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
            waterSurfaceTrail.emitting = active;
        }

        private void HandleSandDustEnter()
        {
            if (_hasCrashed) return;
            PlaySandDustParticles(true);
        }
        
        private void HandleSandDustExit()
        {
            PlaySandDustParticles(false);
        }

        private void PlaySandDustParticles(bool active)
        {
            _sandDustEmission.enabled = active;
        }
    }
}
