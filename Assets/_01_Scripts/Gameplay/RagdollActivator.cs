using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RagdollActivator : MonoBehaviour
    {
        [Header("Character root (parent of all ragdoll RBs, usually no RB here)")]
        public Transform characterRoot;

        [Header("Optional: specific bone for camera to follow (pelvis/hips/etc.)")]
        public Transform ragdollCameraTarget;

        [Header("Projectile components")]
        public Rigidbody projectileRb;
        public Collider projectileCollider;

        [Header("Lift to avoid clipping into water")]
        public float liftUpDistance = 0.5f;

        [Header("Velocity inheritance")]
        public float inheritVelocityMultiplier = 1f;

        [Header("Camera follow")]
        public SlingshotController slingshot;   // drag object with Slingshot3D here

        private Rigidbody[] _ragdollBodies;
        private Collider[] _ragdollColliders;

        private bool _activated = false;
        private Vector3 _lastProjectileVelocity;

        void Start()
        {
            if (projectileRb == null)
                projectileRb = GetComponent<Rigidbody>();

            if (projectileCollider == null)
                projectileCollider = GetComponent<Collider>();

            _ragdollBodies = characterRoot.GetComponentsInChildren<Rigidbody>();
            _ragdollColliders = characterRoot.GetComponentsInChildren<Collider>();

            SetRagdollState(false);
        }

        void FixedUpdate()
        {
            if (!_activated && projectileRb != null && !projectileRb.isKinematic)
            {
                _lastProjectileVelocity = projectileRb.velocity;
            }
        }
        
        public void ActivateRagdoll()
        {
            if (_activated) return;

            Vector3 inheritedVelocity = _lastProjectileVelocity * inheritVelocityMultiplier;

            // stop projectile
            if (projectileRb != null)
            {
                projectileRb.velocity = Vector3.zero;
                projectileRb.angularVelocity = Vector3.zero;
                projectileRb.isKinematic = true;
            }

            if (projectileCollider != null)
                projectileCollider.enabled = false;

            // detach character
            characterRoot.SetParent(null);

            // lift slightly
            Vector3 liftedPos = transform.position;
            liftedPos.y += liftUpDistance;
            characterRoot.position = liftedPos;

            // enable ragdoll
            foreach (var rb in _ragdollBodies)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.velocity = inheritedVelocity;
            }

            foreach (var col in _ragdollColliders)
                col.enabled = true;

            Debug.Log("Ragdoll activated, velocity: " + inheritedVelocity);

            // 🔥 tell camera which transform to follow
            if (slingshot != null)
            {
                // if you assigned a pelvis/hips bone, use that; otherwise fall back to root
                Transform target = ragdollCameraTarget != null ? ragdollCameraTarget : characterRoot;
                slingshot.ChangeFollowSource(target);
            }
            
            _activated = true;
        }

        private void SetRagdollState(bool enable)
        {
            foreach (var rb in _ragdollBodies)
            {
                rb.isKinematic = !enable;
                rb.useGravity = enable;
            }

            foreach (var col in _ragdollColliders)
                col.enabled = enable;
        }
    }
}