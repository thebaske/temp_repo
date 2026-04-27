using System;
using System.Collections;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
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
        [SerializeField] private Vector3 torqueAxis;
        private Rigidbody _rb;
        [SerializeField] private Rigidbody _head;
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
            Vector3 yeetDirection;
            Collision col = Projectile.Instance.CollisionDataObject.CollisionObject;
            if (col != null && col.contactCount > 0)
            {
                yeetDirection = Vector3.Reflect(crashVelocity, col.contacts[0].normal).normalized;
            }
            else
            {
                yeetDirection = crashVelocity.normalized;
            }

            float velocityRemapped = BTools.RemapValues(minMaxYeetVelocity.x, minMaxYeetVelocity.y, mimMaxYeetForce.x,
                mimMaxYeetForce.y, Mathf.Clamp(crashVelocity.magnitude, 0f, minMaxYeetVelocity.y));


            _head.AddForce((yeetDirection.normalized + Vector3.up) * velocityRemapped, ForceMode.VelocityChange);
            
            Vector3 axisOfAngularRotation = Vector3.Cross(yeetDirection, Vector3.up);
            _head.angularVelocity = axisOfAngularRotation * Random.Range(minMaxYeetTorque.x, minMaxYeetTorque.y);
            Debug.DrawRay(transform.position, axisOfAngularRotation * 200, Color.red, 20);
            StartCoroutine(TorqueCoroutine(yeetDirection));
            OnYeetedEvent?.Invoke();
        }

        IEnumerator TorqueCoroutine(Vector3 yeetDirection)
        {
            float counter = 2f;
            while (counter > 0f)
            {
                counter -= Time.deltaTime;

                Vector3 axisOfAngularRotation = Vector3.Cross(yeetDirection, Vector3.up);
                _head.angularVelocity = axisOfAngularRotation * Random.Range(minMaxYeetTorque.x, minMaxYeetTorque.y);
                yield return null;
            }
        }
        [Button("YeetTest")]
        private void YeetTest()
        {
            YeetHim(Vector3.forward * 150);
        }
        [Button("Torque")]
        private void TorqueHim()
        {
            _rb.MoveRotation(Quaternion.Euler(torqueAxis * minMaxYeetTorque.x));
        }
        [Button("RelativeTorque")]
        private void RelTorqueHim()
        {
            _rb.AddRelativeTorque(torqueAxis * Random.Range(minMaxYeetTorque.x, minMaxYeetTorque.y), ForceMode.Force);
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
