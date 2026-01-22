using System.Linq;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RagdollActivator : MonoBehaviour
    {
        [Header("Ragdoll root")]
        public Transform characterRoot;
        [SerializeField] private float ragdollLaunchForce;
        
        // ----- Private -----
        private Rigidbody[] _ragdollBodies;
        private Rigidbody _rootRb;
        private Collider[] _ragdollColliders;
        private bool _activated;

        private void Start()
        {
            _ragdollBodies = characterRoot.GetComponentsInChildren<Rigidbody>().Where(rb => !rb.CompareTag("Ignore")).ToArray();
            _ragdollColliders = characterRoot.GetComponentsInChildren<Collider>().Where(rb => !rb.CompareTag("Ignore")).ToArray();;
            
            _rootRb = characterRoot.GetComponent<Rigidbody>();
            
            SetRagdollState(false);
        }
        
        public void ActivateRagdoll()
        {
            if (_activated) return;

            // detach character
            characterRoot.SetParent(null);

            // enable ragdoll
            foreach (var rb in _ragdollBodies)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                //rb.velocity = inheritedVelocity;
            }

            foreach (var col in _ragdollColliders)
                col.enabled = true;
            
            _rootRb.velocity = characterRoot.forward * ragdollLaunchForce;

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