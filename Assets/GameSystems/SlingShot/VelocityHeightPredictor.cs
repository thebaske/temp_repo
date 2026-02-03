using System;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    [RequireComponent(typeof(Rigidbody))]
    public class VelocityHeightPredictor: MonoBehaviour
    {
        [Header("Surface Layers")]
        public LayerMask groundLayer;
        public LayerMask waterLayer;
        public LayerMask sandLayer;
        
        [Header("Slope Settings")]
        [Tooltip("Maximum slope angle for velocity bonus/penalty")]
        public float maxSlopeAngle = 45f;
        [Tooltip("Percentage bonus when going downhill (0.05 = 5%)")]
        public float downhillBoostPercent = 0.05f;
        [Tooltip("Percentage penalty when going uphill (0.10 = 10%)")]
        public float uphillPenaltyPercent = 0.10f;
        [Tooltip("Slope detection distance")]
        public float slopeDetectionDistance = 3f;
        
        [Header("References")]
        [SerializeField] private Projectile myProjectile;
        [SerializeField] private ProjectileController projectileController;
        
        // Private
        private Rigidbody rb;
        private float velocityCapacity;
        private float currentSlopeAngle;
        private string lastState = "";
        private bool isOnWater;
        private bool isOnSand;
        private bool isOnGround;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            myProjectile.OnLaunched += () =>
            {
                velocityCapacity = myProjectile.GetLaunchForceMagnitude;
            };
        }

        public float VelocityCapacity()
        {
            return velocityCapacity;
        }

        public void SetLaunchSpeed(float magnitude)
        {
            velocityCapacity = magnitude;
        }

        void FixedUpdate()
        {
            if (!myProjectile.IsLaunched || myProjectile.HasCrashed) return;
            
            DetectSurface();
            CalculateSlope();
            SpendVelocityCapacity();
            ApplySlopeVelocityBonus();
        }
        
        /// <summary>
        /// Detects what surface the projectile is currently on
        /// </summary>
        private void DetectSurface()
        {
            RaycastHit hit;
            Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
            
            isOnWater = false;
            isOnSand = false;
            isOnGround = false;
            
            if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 9f, waterLayer))
            {
                isOnWater = true;
                UpdateState("On Water");
            }
            else if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 9f, sandLayer))
            {
                isOnSand = true;
                UpdateState("On Sand");
            }
            else if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 9f, groundLayer))
            {
                isOnGround = true;
                UpdateState("On Ground");
            }
            else
            {
                UpdateState("Airborne");
            }
        }
        
        /// <summary>
        /// Calculates the slope angle based on terrain ahead
        /// </summary>
        private void CalculateSlope()
        {
            if (!isOnGround && !isOnSand) 
            {
                currentSlopeAngle = 0f;
                return;
            }
            
            Vector3 flatDir = new Vector3(rb.velocity.x, 0, rb.velocity.z).normalized;
            Vector3 aheadPoint = transform.position + flatDir * slopeDetectionDistance;
            
            RaycastHit currentHit, aheadHit;
            bool currentGrounded = Physics.Raycast(transform.position + Vector3.up, Vector3.down, out currentHit, 5f, groundLayer | sandLayer);
            bool aheadGrounded = Physics.Raycast(aheadPoint + Vector3.up, Vector3.down, out aheadHit, 5f, groundLayer | sandLayer);
            
            if (currentGrounded && aheadGrounded)
            {
                Vector3 slopeVec = (aheadHit.point - currentHit.point).normalized;
                currentSlopeAngle = Vector3.SignedAngle(flatDir, slopeVec, transform.right);
            }
            else
            {
                currentSlopeAngle = 0f;
            }
        }
        
        /// <summary>
        /// Spends velocity capacity based on surface type and upgrades
        /// </summary>
        private void SpendVelocityCapacity()
        {
            if (velocityCapacity <= 0) return;
            
            float baseSpendRate;
            float multiplier = 1f;
            
            if (isOnWater)
            {
                // Water: slower spending based on board upgrade
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                multiplier = projectileController.GetWaterSpendMultiplier();
            }
            else if (isOnSand)
            {
                // Sand: faster spending, but board upgrade reduces penalty
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                multiplier = projectileController.GetSandSpendMultiplier();
            }
            else if (isOnGround)
            {
                // Ground: normal spending from board upgrade
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
            }
            else
            {
                // Airborne: preserve velocity (no spending), drop is handled by ProjectileDriver
                return;
            }
            
            // Uphill slopes spend velocity faster
            if (currentSlopeAngle > 5f)
            {
                float uphillMultiplier = projectileController.GetUphillSlopeMultiplier();
                multiplier *= uphillMultiplier;
            }
            
            float spendAmount = baseSpendRate * multiplier * Time.fixedDeltaTime;
            velocityCapacity = Mathf.Max(0, velocityCapacity - spendAmount);
        }
        
        /// <summary>
        /// Applies velocity bonus/penalty based on slope (percentage based)
        /// </summary>
        private void ApplySlopeVelocityBonus()
        {
            if (!isOnGround && !isOnSand) return;
            if (Mathf.Abs(currentSlopeAngle) < 2f) return;
            
            Vector3 flatDir = new Vector3(rb.velocity.x, 0, rb.velocity.z).normalized;
            
            if (currentSlopeAngle < -5f)
            {
                // Downhill - add percentage bonus to current speed
                float boostPercent = downhillBoostPercent * (Mathf.Abs(currentSlopeAngle) / maxSlopeAngle);
                float boostAmount = rb.velocity.magnitude * boostPercent * Time.fixedDeltaTime;
                rb.velocity += flatDir * boostAmount;
                
                UpdateState($"Downhill Boost: +{boostPercent:P0}");
            }
            else if (currentSlopeAngle > 5f)
            {
                // Uphill - penalty is already handled by faster velocity spending
                // But we can also reduce velocity slightly here
                float penaltyPercent = uphillPenaltyPercent * (currentSlopeAngle / maxSlopeAngle);
                float penaltyAmount = rb.velocity.magnitude * penaltyPercent * Time.fixedDeltaTime;
                rb.velocity -= flatDir * penaltyAmount;
                
                UpdateState($"Uphill Penalty: -{penaltyPercent:P0}");
            }
        }
        
        /// <summary>
        /// Gets the current slope angle (negative = downhill, positive = uphill)
        /// </summary>
        public float GetCurrentSlopeAngle()
        {
            return currentSlopeAngle;
        }
        
        /// <summary>
        /// Gets what surface the projectile is currently on
        /// </summary>
        public SurfaceType GetCurrentSurface()
        {
            if (isOnWater) return SurfaceType.Water;
            if (isOnSand) return SurfaceType.Sand;
            if (isOnGround) return SurfaceType.Ground;
            return SurfaceType.Air;
        }

        private void UpdateState(string newState)
        {
            if (newState != lastState)
            {
                Debug.Log($"[VelocityPredictor] {newState} | Capacity: {velocityCapacity:F1} | Slope: {currentSlopeAngle:F1}°");
                lastState = newState;
            }
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || rb == null) return;

            // Visualize velocity capacity
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, rb.velocity.normalized * 3f);
            
            // Draw slope direction
            if (Mathf.Abs(currentSlopeAngle) > 2f)
            {
                Gizmos.color = currentSlopeAngle < 0 ? Color.green : Color.red;
                Vector3 slopeDir = Quaternion.Euler(0, 0, currentSlopeAngle) * transform.forward;
                Gizmos.DrawRay(transform.position, slopeDir * 2f);
            }
        }
    }
    
    public enum SurfaceType
    {
        Air,
        Ground,
        Water,
        Sand
    }
}