using System.Linq;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RagdollActivator : MonoBehaviour
    {
        [Header("Ragdoll root")]
        public Transform characterRoot;
        [SerializeField] private float minimumRagdollForwardVelocity;
        
        // ----- Private -----
        private Rigidbody[] _ragdollBodies;
        private Collider[] _ragdollColliders;
        private bool _activated;

        private void Start()
        {
            _ragdollBodies = characterRoot.GetComponentsInChildren<Rigidbody>().Where(rb => !rb.CompareTag("Ignore")).ToArray();
            _ragdollColliders = characterRoot.GetComponentsInChildren<Collider>().Where(rb => !rb.CompareTag("Ignore")).ToArray();;
            
            SetRagdollState(false);
        }
        
        public void ActivateRagdoll(Vector3 inheritedVelocity)
        {
            if (_activated) return;

            if (inheritedVelocity.z < minimumRagdollForwardVelocity) inheritedVelocity.z = minimumRagdollForwardVelocity;
            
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

        public void DeactivateRagdoll()
        {
            SetRagdollState(false);
        }
        public Transform GetPelvis()
        {
            return characterRoot;
        }
    }
}