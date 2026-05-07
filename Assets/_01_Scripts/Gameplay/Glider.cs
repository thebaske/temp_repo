using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Glider : MonoBehaviour
    {
        private static readonly int GliderSpeed = Animator.StringToHash("GliderSpeed");

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private UpgradeModel upgradeModel;
        [SerializeField] private TrailRenderer trailLeft;
        [SerializeField] private TrailRenderer trailRight;
        
        [Header("Velocity Range")]
        [SerializeField] private float minVelocity;
        [SerializeField] private float maxVelocity;

        [Header("Animation Speed Range")]
        [SerializeField] private float minAnimSpeed;
        [SerializeField] private float maxAnimSpeed;

        private Projectile _projectile;
        private bool _useAnimation;
        private bool _hasTrails;
        
        private void Start()
        {
            _useAnimation = true;
            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
            
            if (trailLeft != null && trailRight != null)
                _hasTrails = true;
        }

        private void OnEnable()
        {
            upgradeModel.OnModelActivated += OnModelActivated;
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            upgradeModel.OnModelActivated -= OnModelActivated;
        }

        private void OnCrashed()
        {
            animator.enabled = false;
            _useAnimation = false;
        }

        private void OnModelActivated()
        {
            Projectile.Instance.projectileAnimationSwitcher.SetGliderAnimator(animator);
            Projectile.Instance.projectileAnimationSwitcher.SetGlider(this);
        }

        private void UpdateGliderSpeedAnimation()
        {
            if (!_useAnimation) return;
            
            float speed = _projectile.ProjectileVelocityMagnitude;

            // Normalize velocity to 0–1
            float t = Mathf.InverseLerp(minVelocity, maxVelocity, speed);

            // Map to animation speed
            float animSpeed = Mathf.Lerp(minAnimSpeed, maxAnimSpeed, t);
            if (animator != null)
            {
                animator.SetFloat(GliderSpeed, animSpeed);
            }
        }

        public void EmitTrail(bool value)
        {
            if (!_hasTrails) return;
            trailLeft.emitting = value;
            trailRight.emitting = value;
        }
    }
}
