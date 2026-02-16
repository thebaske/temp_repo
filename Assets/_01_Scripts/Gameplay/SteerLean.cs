using System;
using BasicTools;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SteerLean : MonoBehaviour
    {
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Transform boardAndGliderRoot;
        public float maxLeanAngle = 25f;
        public float leanSmoothing = 8f;
        [SerializeField] private Rigidbody projectileRigidBody;
        [SerializeField] private float minMaxPitch = 35;
        [SerializeField] private GroundRaycaster groundRaycaster;
        [Space]
        public bool useTweenInstead;
        public float leanDuration;
        public Ease leanEase;
        
        // This is set by Projectile script
        [HideInInspector] public float steerInput;

        private Quaternion _baseRot;
        private Quaternion _newValue;
        private Quaternion _targetRot;
        private Tween _leanTween;
        
        private Projectile _projectile;

        private void Start()
        {
            _baseRot = modelRoot.localRotation;
            _newValue = _baseRot;
            
            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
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
            if (useTweenInstead)
                New();
            else
                Old();
        }

        private void Old()
        {
            steerInput = _projectile.HorizontalInput;
            
            float lean = -steerInput * maxLeanAngle;
            Vector3 cross = Vector3.Cross(Vector3.forward, projectileRigidBody.velocity.normalized.FlattenedZY());
            float dot = Vector3.Dot(Vector3.right, cross);
            float lerpSpeed = leanSmoothing;
            
            float remapped = BTools.RemapValues(-1, 1, -minMaxPitch, minMaxPitch, dot);
            if (groundRaycaster.IsGrounded)
            {
                remapped = 0;
            }
            Quaternion target = _baseRot * Quaternion.Euler(remapped, 0f, lean); // Lean on Z axis

            _newValue = Quaternion.Slerp(_newValue, target, Time.deltaTime * lerpSpeed);

            modelRoot.localRotation = _newValue;
            boardAndGliderRoot.localRotation = _newValue;
        }

        private void New()
        {
            steerInput = _projectile.HorizontalInput;
            
            float lean = -steerInput * maxLeanAngle;
            Vector3 cross = Vector3.Cross(Vector3.forward, projectileRigidBody.velocity.normalized.FlattenedZY());
            float dot = Vector3.Dot(Vector3.right, cross);
            float remapped = BTools.RemapValues(-1, 1, -minMaxPitch, minMaxPitch, dot);
            _targetRot = _baseRot * Quaternion.Euler(remapped, 0f, lean); // Lean on Z axis
            
            _leanTween?.Kill(false);

            Quaternion start = _newValue;
            Quaternion end = _targetRot;

            _leanTween = DOVirtual.Float(0f, 1f, leanDuration, t =>
                {
                    _newValue = Quaternion.Slerp(start, end, t);
                    modelRoot.localRotation = _newValue;
                    boardAndGliderRoot.localRotation = _newValue;
                })
                .SetEase(leanEase)
                .SetUpdate(UpdateType.Late);
        }
    }
}