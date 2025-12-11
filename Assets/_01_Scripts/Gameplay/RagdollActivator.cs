using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RagdollActivator : MonoBehaviour
    {
        [Header("Character root (parent of all ragdoll RBs, usually no RB here)")]
        public Transform characterRoot;

        [Header("Projectile components")]
        public Rigidbody projectileRb;
        public Collider projectileCollider;

        [Header("Velocity inheritance")]
        public float inheritVelocityMultiplier = 1f;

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