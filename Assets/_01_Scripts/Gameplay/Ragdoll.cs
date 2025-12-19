using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Ragdoll : MonoBehaviour
    {
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float downVelocityAmountForSfx;
        private float _rbYVelocityMinBeforeCollision;

        private Rigidbody _rb;
        private bool _canCheckCollision;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnCrashed()
        {
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _canCheckCollision = true;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_canCheckCollision) return;
            
            if (collision.gameObject.layer.IsInMask(waterLayer))
            {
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

        private void FixedUpdate()
        {
            if (!_canCheckCollision) return;

            float rbYVelocity = _rb.velocity.y;

            if (rbYVelocity < _rbYVelocityMinBeforeCollision)
                _rbYVelocityMinBeforeCollision = rbYVelocity;
        }
    }
}
