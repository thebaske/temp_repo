using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Ragdoll : MonoBehaviour
    {
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private ParticleSystem waterSurfaceParticle;
        [SerializeField] private float downVelocityAmountForSfx;
        private float _rbYVelocityMinBeforeCollision;

        private Rigidbody _rb;
        private bool _canCheckCollision;
        
        private ParticleSystem.EmissionModule _waterParticleEmission;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            _waterParticleEmission = waterSurfaceParticle.emission;
            waterSurfaceParticle.Play();
            _waterParticleEmission.enabled = false;
            
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnCrashed()
        {
            _canCheckCollision = true;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_canCheckCollision) return;

            if (collision.gameObject.layer.IsInMask(environmentLayer))
            {
                SoundManager.Instance.PlayGroundHitSfx();
            }
            else if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                PlayWaterParticles(true);
                
                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForSfx)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    SoundManager.Instance.PlayWaterHitSfx();
                }
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForSfx)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    SoundManager.Instance.PlayGroundHitSfx();
                }
            }
        }
        
        private void OnCollisionExit(Collision collision)
        {
            if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                PlayWaterParticles(false);
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
            }
        }

        private void FixedUpdate()
        {
            if (!_canCheckCollision) return;

            float rbYVelocity = _rb.velocity.y;

            if (rbYVelocity < _rbYVelocityMinBeforeCollision)
                _rbYVelocityMinBeforeCollision = rbYVelocity;
        }
        
        private void PlayWaterParticles(bool active)
        {
            _waterParticleEmission.enabled = active;
        }
    }
}
