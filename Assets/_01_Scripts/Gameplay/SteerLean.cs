using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using BasicTools;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using GameSystems.OnScreenJoystick;
using UnityEngine;
using UnityEngine.Serialization;

namespace _01_Scripts.Gameplay
{
    public class SteerLean : MonoBehaviour
    {
        [SerializeField] private GameplaySettings settings;
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Transform boardAndGliderRoot;
        [SerializeField] private Transform pivot;
        public float maxLeanAngle = 25f;
        public float leanSmoothingXaxis = 8f;
         public float leanSmoothingZaxis = 3f;
         public float leanReturnSpeedXaxis = 2;
         public float leanReturnSpeedZaxis = 2;
        [SerializeField] private Rigidbody projectileRigidBody;
        [SerializeField] private float minMaxPitch = 35;
        [SerializeField] private GroundRaycaster groundRaycaster;
        [Space]
        //public bool useTweenInstead;
        // public float leanDuration;
        // public Ease leanEase;
        // [SerializeField] private bool useJoystick;
        
        // This is set by Projectile script
        [HideInInspector] public float steerInput;

        private Quaternion _baseRot;
        private Quaternion _newValue;
        private Quaternion _targetRot;
        private Tween _leanTween;

        private Vector3 _modelRootBaseOffset;
        private Vector3 _boardBaseOffset;

        private Projectile _projectile;
        private PlayFlowManagement _playFlow;
        private PlayerState _currentPlayerState;

        private void Start()
        {
            _baseRot = modelRoot.localRotation;
            _newValue = _baseRot;

            _modelRootBaseOffset = modelRoot.localPosition - pivot.localPosition;
            _boardBaseOffset = boardAndGliderRoot.localPosition - pivot.localPosition;

            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
            InjectorMaster.GetDependency<PlayFlowManagement>(pfm =>
            {
                _playFlow = pfm;
                _playFlow.OnPlayerStateChanged += state => _currentPlayerState = state;
            });
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
        }

        private void OnCrashed()
        {
            enabled = false;
        }

        private void LateUpdate()
        {
            Old();
        }

        private void Old()
        {
            if (_playFlow != null && _playFlow.CurrentPlayState != PlayState.Play)
            {
                return;
            }
            steerInput = _projectile.IsDeathSlowdownActive ? 0f : _projectile.HorizontalInput;

            // Below the death-slowdown threshold we want the model fully erect — no Z lean
            // regardless of input. Mirrors the steeringMult gate on the Projectile side, but
            // also drives the actual rotation snap (see currentZ MoveTowardsAngle below).
            float velocityMag = projectileRigidBody.velocity.magnitude;
            bool belowDeathThreshold = velocityMag < _projectile.GetVelocityThresholdToActivateRagdoll();

            // 1. Calculate Targets
            float targetLeanZ = belowDeathThreshold ? 0f : -steerInput * maxLeanAngle;
    
            Vector3 cross = Vector3.Cross(Vector3.forward, projectileRigidBody.velocity.normalized.FlattenedZY());
            float dot = Vector3.Dot(Vector3.right, cross);
            float targetPitchX = BTools.RemapValues(-1, 1, -minMaxPitch, minMaxPitch, dot);

            // 2. Define Independent Speeds
            // Use smoothing speed when there's active input, return speed when releasing to neutral
            bool hasSteerInput = Mathf.Abs(steerInput) > 0.01f;
            float lerpSpeedZ = hasSteerInput ? leanSmoothingZaxis : leanReturnSpeedZaxis;
            float lerpSpeedX;

            if (!_projectile.IsBoosting && (groundRaycaster.IsGrounded || _currentPlayerState == PlayerState.AirBorne))
            {
                targetPitchX = 0;
                lerpSpeedX = leanReturnSpeedXaxis * 15f;
            }
            else
            {
                bool hasPitchInput = Mathf.Abs(OnScreenFloatingJoystick.JoystickValue.y) > 0.01f;
                lerpSpeedX = hasPitchInput ? leanSmoothingXaxis : leanReturnSpeedXaxis;
                targetPitchX = BTools.RemapValues(-1, 1, -minMaxPitch, minMaxPitch, OnScreenFloatingJoystick.JoystickValue.y);
            }

            // 3. Smooth components independently
            // We use LerpAngle to handle the 360/0 degree wrap-around safely
            float currentX = Mathf.LerpAngle(modelRoot.localEulerAngles.x, targetPitchX, Time.deltaTime * lerpSpeedX);
            // Below death threshold: MoveTowardsAngle hits exactly 0 (LerpAngle would leave a
            // residual tilt forever). Otherwise: keep the smooth lerp for normal play.
            float currentZ = belowDeathThreshold
                ? Mathf.MoveTowardsAngle(modelRoot.localEulerAngles.z, 0f, leanReturnSpeedZaxis * 15f * Time.deltaTime)
                : Mathf.LerpAngle(modelRoot.localEulerAngles.z, targetLeanZ, Time.deltaTime * lerpSpeedZ);

            // 4. Combine and Apply
            // We multiply by _baseRot to maintain the original offset logic
            _newValue = _baseRot * Quaternion.Euler(currentX, 0f, currentZ);

            // Rotation delta from base orientation (in parent-local space)
            Quaternion leanDelta = _newValue * Quaternion.Inverse(_baseRot);

            // Rotate around pivot: reposition + reorient
            modelRoot.localPosition = pivot.localPosition + leanDelta * _modelRootBaseOffset;
            modelRoot.localRotation = _newValue;

            boardAndGliderRoot.localPosition = pivot.localPosition + leanDelta * _boardBaseOffset;
            boardAndGliderRoot.localRotation = _newValue;
        }

    }
}