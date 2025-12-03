using System;
using _01_Scripts.Managers;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RagdollActivator ragdollActivator;
        [SerializeField] private DistanceTracker distanceTracker;

        [Header("Settings")]
        [SerializeField] private float flyCamActivateDelayAfterLaunch = 0.2f;
        [SerializeField] private float velocityThresholdToActivateRagdoll = 3f;
        [ShowInInspector, ReadOnly] private float _velocityDisplay;

        [Header("Flag Settings")]
        [SerializeField] private GameObject flagPrefab;
        [SerializeField] private Transform ragdollRoot;
        [SerializeField] private Vector3 flagOffset = Vector3.zero;
        [SerializeField] private float ragdollStopDelay = 1.2f;
        [SerializeField] private string flagDistanceFormat = "{0:0} M";

        private bool _ragdollActivated = false;
        private bool _flagPlaced = false;
        private float _ragdollTimer = 0f;

        [Header("Fly Settings")]
        public float turnStrength = 80f;
        public float tiltAmount = 25f;
        public float tiltSpeed = 5f;
        public float steerSharpness = 2f;

        public bool IsAirborne { get; set; }

        // ---------------- WATER FX ----------------

        [Header("Water Settings")]
        [SerializeField] private string waterTag = "Water";

        [Tooltip("Side water spray particles")]
        [SerializeField] private ParticleSystem[] sideWaterParticles;

        [Tooltip("Splash on first water touch")]
        [SerializeField] private ParticleSystem waterEntrySplash;

        [Header("Debug")]
        [SerializeField] private bool debugWater = true;

        private bool _isOnWater;

        // ---------------- JUMP PAD ----------------

        [Header("Jump Pad Settings")]
        [SerializeField] private float jumpPadForce = 15f;
        [SerializeField] private float jumpPadUpBoost = 1.0f;

        // ---------------- INTERNAL ----------------

        private InputManager _inputManager;
        private Rigidbody _rb;
        private bool _isDragging;
        private bool _canCheckCrash;

        private void Awake()
        {
            _inputManager = InputManager.Instance;
            _rb = GetComponent<Rigidbody>();

            SetSideWaterParticles(false);

            if (waterEntrySplash != null)
            {
                waterEntrySplash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void OnEnable()
        {
            _inputManager.OnPressStart += OnPressStart;
            _inputManager.OnPressEnd += OnPressEnd;
        }

        private void OnDisable()
        {
            _inputManager.OnPressStart -= OnPressStart;
            _inputManager.OnPressEnd -= OnPressEnd;
        }

        private void OnPressStart(Vector2 value)
        {
            if (IsAirborne)
                _isDragging = true;
        }

        private void OnPressEnd(Vector2 value)
        {
            _isDragging = false;
        }

        // ============================================================
        //        COLLISION + TRIGGER SYSTEM (WATER + JUMPPAD)
        // ============================================================

        private void OnCollisionEnter(Collision collision)
        {
            _canCheckCrash = true;

            HandleWaterEnter(collision.collider);

            if (!collision.collider.CompareTag(waterTag))
            {
                IsAirborne = false;
                if (debugWater) Debug.Log($"[WaterDebug] Hit solid: {collision.gameObject.name}");
                SetSideWaterParticles(false);
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            HandleWaterStay(collision.collider);
        }

        private void OnCollisionExit(Collision collision)
        {
            HandleWaterExit(collision.collider);
        }

        private void OnTriggerEnter(Collider other)
        {
            HandleWaterEnter(other);

            // NEW: JumpPad logic
            if (other.CompareTag("JumpPad"))
                BounceFromJumpPad(other.transform);
        }

        private void OnTriggerStay(Collider other)
        {
            HandleWaterStay(other);

            // optional: repeatable bounce
            if (other.CompareTag("JumpPad"))
                BounceFromJumpPad(other.transform);
        }

        private void OnTriggerExit(Collider other)
        {
            HandleWaterExit(other);
        }

        // ============================================================
        //                        WATER HELPERS
        // ============================================================

        private void HandleWaterEnter(Collider col)
        {
            if (!col.CompareTag(waterTag))
                return;

            if (!_isOnWater && debugWater)
                Debug.Log($"[WaterDebug] ENTER water via {col.name}");

            _isOnWater = true;
            SetSideWaterParticles(true);

            if (waterEntrySplash != null && !waterEntrySplash.isPlaying)
            {
                waterEntrySplash.transform.position = transform.position;
                waterEntrySplash.Play();
            }
        }

        private void HandleWaterStay(Collider col)
        {
            if (col.CompareTag(waterTag))
                _isOnWater = true;
        }

        private void HandleWaterExit(Collider col)
        {
            if (!col.CompareTag(waterTag)) return;

            if (debugWater)
                Debug.Log($"[WaterDebug] EXIT water via {col.name}");

            _isOnWater = false;
            SetSideWaterParticles(false);
        }

        private void SetSideWaterParticles(bool active)
        {
            if (sideWaterParticles == null) return;

            foreach (var ps in sideWaterParticles)
            {
                if (ps == null) continue;

                if (active && !ps.isPlaying) ps.Play();
                else if (!active && ps.isPlaying) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // ============================================================
        //                    JUMP PAD (NEW FEATURE)
        // ============================================================

        private void BounceFromJumpPad(Transform pad)
        {
            if (debugWater)
                Debug.Log("[JumpPad] Bounce!");

            SetToKinematic(false);
            IsAirborne = true;
            _canCheckCrash = false; // prevent immediate ragdoll

            // Reset downward velocity
            Vector3 v = _rb.velocity;
            v.y = 0f;
            _rb.velocity = v;

            // Direction = UP + pad forward
            Vector3 dir = pad.up * jumpPadUpBoost + pad.forward;
            dir.Normalize();

            _rb.AddForce(dir * jumpPadForce, ForceMode.VelocityChange);

            // resume flying camera
            CamController.Instance.UseFlyCam();

            // restart distance tracking
            if (distanceTracker != null)
                distanceTracker.ResetTracking();
        }

        // ============================================================
        //                        FIXED UPDATE
        // ============================================================

        private void FixedUpdate()
        {
            _velocityDisplay = _rb.velocity.magnitude;

            if (_canCheckCrash &&
                !_ragdollActivated &&
                _rb.velocity.magnitude < velocityThresholdToActivateRagdoll)
            {
                _ragdollActivated = true;
                _ragdollTimer = 0f;

                ragdollActivator.ActivateRagdoll();
                SetSideWaterParticles(false);
            }

            if (_ragdollActivated && !_flagPlaced)
            {
                _ragdollTimer += Time.fixedDeltaTime;
                if (_ragdollTimer >= ragdollStopDelay)
                    PlaceFlag();
            }

            ControlFlying();
        }

        // ============================================================
        //                       FLY CONTROL
        // ============================================================

        private void ControlFlying()
        {
            if (!IsAirborne || !_isDragging) return;
            if (_rb.isKinematic) return;

            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;

            float turnAmount = horizontal * turnStrength * Time.fixedDeltaTime;
            transform.Rotate(0f, turnAmount, 0f, Space.World);

            float targetTiltZ = -horizontal * tiltAmount;

            Quaternion targetRotation = Quaternion.Euler(
                transform.eulerAngles.x,
                transform.eulerAngles.y,
                targetTiltZ
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                tiltSpeed * Time.fixedDeltaTime
            );

            float speed = _rb.velocity.magnitude;
            Vector3 desiredVelocity = transform.forward * speed;

            _rb.velocity = Vector3.Lerp(
                _rb.velocity,
                desiredVelocity,
                steerSharpness * Time.fixedDeltaTime
            );
        }

        // ============================================================
        //               FLAG SPAWN & DISTANCE STOP
        // ============================================================

        private void PlaceFlag()
        {
            _flagPlaced = true;

            if (distanceTracker != null)
                distanceTracker.StopTracking();

            if (flagPrefab == null)
            {
                Debug.LogWarning("[Projectile] No flag prefab!");
                return;
            }

            Transform src = ragdollRoot != null ? ragdollRoot : transform;

            Vector3 pos = src.position + flagOffset;
            Quaternion rot = flagPrefab.transform.rotation;

            GameObject flag = Instantiate(flagPrefab, pos, rot);
            flag.SetActive(true);

            if (distanceTracker != null)
            {
                TMP_Text t = flag.GetComponentInChildren<TMP_Text>();
                if (t != null)
                {
                    t.text = string.Format(flagDistanceFormat, distanceTracker.CurrentDistance);
                }
            }
        }

        // ============================================================
        //                        PUBLIC API
        // ============================================================

        public void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public void LaunchProjectile(Vector3 force)
        {
            if (IsAirborne) return;

            IsAirborne = true;
            SetToKinematic(false);

            _ragdollActivated = false;
            _flagPlaced = false;
            _ragdollTimer = 0f;

            if (distanceTracker != null)
                distanceTracker.ResetTracking();

            _rb.AddForce(force, ForceMode.Impulse);

            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false);
        }

        public Rigidbody GetRigidbody() => _rb;
    }
}
