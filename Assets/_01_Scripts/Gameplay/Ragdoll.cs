using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace _01_Scripts.Gameplay
{
    public class Ragdoll : MonoBehaviour
    {
        public UnityEvent OnYeetedEvent;
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private ParticleSystem waterSurfaceParticle;
        [SerializeField] private float downVelocityAmountForSfx;
        private float _rbYVelocityMinBeforeCollision;
        [SerializeField] private Vector2 minMaxYeetVelocity;
        [SerializeField] private Vector2 mimMaxYeetForce;
        [SerializeField] private Vector2 minMaxYeetTorque;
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
            YeetHim(Projectile.Instance.ProjectileVelocity);
        }

        private void YeetHim(Vector3 crashVelocity)
        {
            float velocityRemapped = BTools.RemapValues(minMaxYeetVelocity.x, minMaxYeetVelocity.y, mimMaxYeetForce.x,
                mimMaxYeetForce.y, Mathf.Clamp(crashVelocity.magnitude, 0f, minMaxYeetVelocity.y));
            Vector3 explosionPosition = -Projectile.Instance.ProjectileVelocity.normalized * 1.5f + Vector3.down * 1.2f;
           _rb.AddExplosionForce(velocityRemapped, transform.position + explosionPosition, 150);
            
            //_rb.AddForce((transform.forward + transform.up) * velocityRemapped, ForceMode.Impulse);
            Debug.DrawRay(transform.position + explosionPosition, Vector3.up * 100, Color.blue, 10f);
            Vector3 randomVector = Random.insideUnitSphere;
            Vector3 torqueVector = Random.Range(minMaxYeetTorque.x, minMaxYeetTorque.y) * randomVector;
          _rb.AddTorque(-transform.forward * Random.Range(minMaxYeetTorque.x, minMaxYeetTorque.y), ForceMode.Impulse);
            OnYeetedEvent?.Invoke();
        }

        [Button("YeetTest")]
        private void YeetTest()
        {
            YeetHim(Vector3.forward * 150);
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
