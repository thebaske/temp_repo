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
        [SerializeField] private SteerLean spineLean;
        [SerializeField] private SimpleHandGrip handGrip;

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

        // ---------------- GLIDER UPGRADE (AIR TIME) ----------------

        [Header("Glider Upgrade (Air Time)")]
        [Tooltip("Upgrade level for glider (0 = no boost).")]
        [SerializeField] private int gliderLevel = 0;

        [Header("Airborne Speed Boost")]
        [SerializeField] private float airborneForwardBoost = 0.3f;      // base boost
        [SerializeField] private float airborneBoostPerLevel = 0.5f;     // upgrade scaling

        [Tooltip("Base upward acceleration during boost (at level 0).")]
        [SerializeField] private float baseLift = 0f;

        [Tooltip("Extra upward acceleration per glider level.")]
        [SerializeField] private float liftPerLevel = 0.8f;

        [Tooltip("Base duration of glider boost after launch (seconds).")]
        [SerializeField] private float baseBoostDuration = 0.6f;

        [Tooltip("Extra boost duration per glider level (seconds).")]
        [SerializeField] private float boostDurationPerLevel = 0.25f;

        private float _gliderBoostTimeRemaining = 0f;

        // ---------------- BOARD UPGRADE (SURFACE GLIDE) ----------------

        [Header("Board Upgrade (Surface Glide)")]
        [Tooltip("Upgrade level for board (better glide on water/sand).")]
        [SerializeField] private int boardLevel = 0;

        [Tooltip("Base drag when sliding on surface (what you previously had on Rigidbody.drag).")]
        [SerializeField] private float baseSurfaceDrag = 0.8f;

        [Tooltip("How much of surface drag is reduced per board level (0-1).")]
        [SerializeField, Range(0f, 0.5f)] private float dragReductionPerLevel = 0.12f;

        [Tooltip("Minimum drag when fully upgraded (prevents infinite sliding).")]
        [SerializeField] private float minSurfaceDrag = 0.1f;

        [Tooltip("Air drag when fully airborne (usually small or zero).")]
        [SerializeField] private float airDrag = 0.02f;

        // ---------------- WATER FX ----------------

        [Header("Water Settings")]
        [SerializeField] private string waterTag = "Water";

        [Tooltip("Side water spray particles (looping, placed on the character)")]
        [SerializeField] private ParticleSystem[] sideWaterParticles;

        [Tooltip("Optional one-shot splash on first water touch")]
        [SerializeField] private ParticleSystem waterEntrySplash;

        [Header("Debug")]
        [SerializeField] private bool debugWater = true;

        private bool _isOnWater;

        // ---------------- INTERNAL ----------------

        private InputManager _inputManager;
        private Rigidbody _rb;
        private bool _isDragging;
        private bool _canCheckCrash;

        private void Awake()
        {
            _inputManager = InputManager.Instance;
            _rb = GetComponent<Rigidbody>();

            // NEW: auto-assign handGrip if not wired in inspector
            if (handGrip == null)
            {
                handGrip = GetComponentInChildren<SimpleHandGrip>();
                if (handGrip == null)
                    Debug.LogWarning("[Projectile] SimpleHandGrip not found in children!", this);
            }

            // you can zero out Rigidbody.drag in inspector and let code control it
            _rb.drag = airDrag;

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

        // -------- COLLISION / TRIGGER HANDLING --------

        private void OnCollisionEnter(Collision collision)
        {
            _canCheckCrash = true;
            HandleWaterEnter(collision.collider);

            // solid hit (non-water) ends air control
            if (!collision.collider.CompareTag(waterTag))
            {
                IsAirborne = false;
                if (debugWater) Debug.Log($"[WaterDebug] Hit solid: {collision.gameObject.name} → stop airborne");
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
        }

        private void OnTriggerStay(Collider other)
        {
            HandleWaterStay(other);
        }

        private void OnTriggerExit(Collider other)
        {
            HandleWaterExit(other);
        }

        // -------- COMMON WATER HELPERS --------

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
            if (!col.CompareTag(waterTag))
                return;

            _isOnWater = true;
        }

        private void HandleWaterExit(Collider col)
        {
            if (!col.CompareTag(waterTag))
                return;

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

                if (active && !ps.isPlaying)
                    ps.Play();
                else if (!active && ps.isPlaying)
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // ---------------- FIXED UPDATE ----------------

        private void FixedUpdate()
        {
            _velocityDisplay = _rb.velocity.magnitude;

            // trigger ragdoll once when we slow down enough
            if (_canCheckCrash &&
                !_ragdollActivated &&
                _rb.velocity.magnitude < velocityThresholdToActivateRagdoll)
            {
                _ragdollActivated = true;
                _ragdollTimer = 0f;

                ragdollActivator.ActivateRagdoll();
                SetSideWaterParticles(false);

                // stop glider boost once we ragdoll
                _gliderBoostTimeRemaining = 0f;

                if (handGrip != null)
                    handGrip.SetActive(IsAirborne && !_ragdollActivated);
            }

            // once ragdoll is active, wait a bit, then place flag
            if (_ragdollActivated && !_flagPlaced)
            {
                _ragdollTimer += Time.fixedDeltaTime;
                if (_ragdollTimer >= ragdollStopDelay)
                {
                    PlaceFlag();
                }
            }

            // ---------- GLIDER LIFT BOOST (AIR TIME) ----------
            if (IsAirborne &&
                !_rb.isKinematic &&
                !_ragdollActivated &&
                !_isOnWater &&                     // only true air, not sliding on water
                _gliderBoostTimeRemaining > 0f)
            {
                _gliderBoostTimeRemaining -= Time.fixedDeltaTime;

                float liftAccel = baseLift + gliderLevel * liftPerLevel;
                if (liftAccel > 0f)
                {
                    _rb.AddForce(Vector3.up * liftAccel, ForceMode.Acceleration);
                }
            }

            // ---------- AIRBORNE SPEED BOOST ----------
            if (IsAirborne && !_rb.isKinematic && !_ragdollActivated)
            {
                // horizontal forward
                Vector3 flatForward = transform.forward;
                flatForward.y = 0f;
                flatForward.Normalize();

                float boost = airborneForwardBoost + airborneBoostPerLevel * gliderLevel;
                _rb.AddForce(flatForward * boost, ForceMode.Acceleration);
            }

            // ---------- BOARD DRAG CONTROL (SURFACE GLIDE) ----------
            ApplyBoardDrag();

            ControlFlying();

            // hands grip glider only while flying and not ragdolled
            if (handGrip != null)
                handGrip.SetActive(IsAirborne && !_ragdollActivated);
        }


        // ---------------- BOARD DRAG HELPER ----------------

        private void ApplyBoardDrag()
        {
            if (_rb == null) return;

            // If ragdolled, keep normal surface drag so we don't slide forever
            if (_ragdollActivated)
            {
                _rb.drag = baseSurfaceDrag;
                return;
            }

            // Airborne (not on water / not grounded): use air drag
            if (IsAirborne && !_isOnWater)
            {
                _rb.drag = airDrag;
            }
            else
            {
                // On water or grounded: use reduced surface drag based on board level
                float factor = 1f - dragReductionPerLevel * boardLevel;
                // factor in [minFactor, 1]
                float minFactor = minSurfaceDrag / Mathf.Max(baseSurfaceDrag, 0.0001f);
                factor = Mathf.Clamp(factor, minFactor, 1f);

                _rb.drag = baseSurfaceDrag * factor;
            }
        }

        // ---------------- FLY CONTROL ----------------

        private void ControlFlying()
        {
            if (!IsAirborne || !_isDragging) return;
            if (_rb.isKinematic) return;

            // 1) Read input left/right
            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;
            if (spineLean != null)
                spineLean.steerInput = horizontal;

            // 2) Turn around Y only (like a plane)
            float turnAmount = horizontal * turnStrength * Time.fixedDeltaTime;
            transform.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually, but don't let X tilt go wild
            float targetTiltZ = -horizontal * tiltAmount;

            // keep yaw (Y), force pitch (X) to 0 to avoid nose-up/nose-down madness
            float currentYaw = transform.eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(
                0f,              // force flat pitch in world space
                currentYaw,
                targetTiltZ
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                tiltSpeed * Time.fixedDeltaTime
            );

            // 4) Steer HORIZONTAL velocity only (XZ), keep current vertical speed
            Vector3 vel = _rb.velocity;

            // horizontal velocity (on XZ plane)
            Vector3 horizVel = new Vector3(vel.x, 0f, vel.z);
            float speed = horizVel.magnitude;

            if (speed > 0.01f)
            {
                // only use horizontal forward direction
                Vector3 flatForward = transform.forward;
                flatForward.y = 0f;
                flatForward.Normalize();

                Vector3 desiredHorizVel = flatForward * speed;

                // steer horizontal part toward forward
                Vector3 newHorizVel = Vector3.Lerp(
                    horizVel,
                    desiredHorizVel,
                    steerSharpness * Time.fixedDeltaTime
                );

                _rb.velocity = new Vector3(newHorizVel.x, vel.y, newHorizVel.z);
            }
        }

        // ---------------- FLAG & DISTANCE ----------------

        private void PlaceFlag()
        {
            _flagPlaced = true;

            if (distanceTracker != null)
            {
                distanceTracker.StopTracking();
            }

            if (flagPrefab == null)
            {
                Debug.LogWarning("[Projectile] Flag prefab not assigned.");
                return;
            }

            Transform source = ragdollRoot != null ? ragdollRoot : transform;

            Vector3 flagPos = source.position + flagOffset;
            Quaternion flagRot = flagPrefab.transform.rotation;

            GameObject flagInstance = Instantiate(flagPrefab, flagPos, flagRot);
            flagInstance.SetActive(true);

            if (distanceTracker != null)
            {
                var text = flagInstance.GetComponentInChildren<TMP_Text>();
                if (text != null)
                {
                    float distance = distanceTracker.CurrentDistance;
                    text.text = string.Format(flagDistanceFormat, distance);
                }
            }
        }

        // ---------------- PUBLIC API ----------------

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
            {
                distanceTracker.ResetTracking();
            }

            _rb.AddForce(force, ForceMode.Impulse);

            // start glider boost window based on glider level
            _gliderBoostTimeRemaining =
                Mathf.Max(0f, baseBoostDuration + gliderLevel * boostDurationPerLevel);

            if (handGrip != null)
                handGrip.SetActive(true);

            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false);
        }

        public Rigidbody GetRigidbody() => _rb;
    }
}
