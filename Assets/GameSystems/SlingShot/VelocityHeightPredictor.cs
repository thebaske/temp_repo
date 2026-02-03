using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    [RequireComponent(typeof(Rigidbody))]
    public class VelocityHeightPredictor: MonoBehaviour
    {
        [Header("Detection")]
        public float lookAheadDistance = 5f;
        public int rayCount = 5;
        public float raySpacing = 1.2f;
        public LayerMask groundLayer;
        [SerializeField] private bool useVelocityHeightPredictor = false;
        [Header("Alignment Settings")]
        [Tooltip("How fast the velocity aligns to the slope")]
        public float alignmentSmoothness = 10f; 
        public float maxSlopeAngle = 45f;
        public float hoverHeight = 1.2f;

        private Rigidbody rb;
        private Vector3 visualSlopeVec;
        private string lastState = "";
        [SerializeField] private Projectile myProjectile;
        [SerializeField] private float velocityCapacity;

        private void OnEnable()
        {
            myProjectile.OnLaunched += () =>
            {
                velocityCapacity = myProjectile.GetLaunchForceMagnitude;
            };
        }

        public float VeolocityCapacity()
        {
            return velocityCapacity;
        }

        public void SetLaunchSpeed(float magnitude)
        {
            velocityCapacity = magnitude;
        }
        void Start()
        {
            if (!useVelocityHeightPredictor) return;
            rb = GetComponent<Rigidbody>();
            rb.useGravity = true; // Keep gravity for the "natural" feel
        }

        void FixedUpdate()
        {
            if (!useVelocityHeightPredictor) return;
            AlignVelocityToTerrain();
        }

        void AlignVelocityToTerrain()
        {
            Vector3 currentVel = rb.velocity;
            if (currentVel.magnitude < 0.5f) return; // Don't align if nearly stationary

            Vector3 flatDir = new Vector3(currentVel.x, 0, currentVel.z).normalized;
            
            // 1. Raycast for terrain "story"
            RaycastHit centerHit;
            bool centerGrounded = Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out centerHit, 10f, groundLayer);
            
            Vector3 lookAheadPoint = transform.position + (flatDir * raySpacing * 2f);
            RaycastHit aheadHit;
            bool aheadGrounded = Physics.Raycast(lookAheadPoint + Vector3.up * 2f, Vector3.down, out aheadHit, 10f, groundLayer);

            if (centerGrounded && aheadGrounded)
            {
                // 2. Define the Slope Vector
                Vector3 terrainSlopeVec = (aheadHit.point - centerHit.point).normalized;
                visualSlopeVec = terrainSlopeVec;

                float terrainAngle = Vector3.SignedAngle(flatDir, terrainSlopeVec, transform.right);

                // 3. Logic Gate
                if (Mathf.Abs(terrainAngle) <= maxSlopeAngle)
                {
                    UpdateState("Aligning Velocity to Slope");

                    // 4. THE PROJECTED VECTOR
                    // Project the current velocity onto the slope to get the 'correct' direction
                    Vector3 projectedVel = Vector3.ProjectOnPlane(currentVel, centerHit.normal);
                    
                    // Maintain original speed (magnitude)
                    projectedVel = projectedVel.normalized * currentVel.magnitude;

                    // 5. Smoothly LERP the velocity
                    rb.velocity = Vector3.Lerp(rb.velocity, projectedVel, Time.fixedDeltaTime * alignmentSmoothness);

                    // 6. Height Correction (Gentle)
                    // We still use a tiny bit of MovePosition just to keep the 'hoverHeight' consistent
                    float targetY = centerHit.point.y + hoverHeight;
                    Vector3 targetPos = new Vector3(rb.position.x, Mathf.Lerp(rb.position.y, targetY, Time.fixedDeltaTime * 5f), rb.position.z);
                    rb.MovePosition(targetPos);
                }
                else
                {
                    UpdateState("Steep Slope: Normal Physics");
                }
            }
            else
            {
                UpdateState("Airborne");
            }
        }

        private void UpdateState(string newState)
        {
            if (newState != lastState)
            {
                Debug.Log($"[SlopeLogic] {newState}");
                lastState = newState;
            }
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || rb == null) return;

            // Visualize the velocity alignment intent
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, rb.velocity.normalized * 3f);

            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, visualSlopeVec * 3f);
        }
    }
}