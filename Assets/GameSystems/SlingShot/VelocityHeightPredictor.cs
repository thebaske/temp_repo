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
        
        [Header("Velocity Preservation Curve")]
        [Tooltip("Curve defining how velocity preservation changes based on current speed.\nX: Velocity ratio (0-1, where 1 = initial launch speed)\nY: Preservation coefficient (1 = normal spend, 0 = max spend)\nExample: At high speed (X=1), Y should be ~1 (preserve well). At low speed (X=0.1), Y should be ~0.2 (spend fast)")]
        public AnimationCurve velocityPreservationCurve = new AnimationCurve(
            new Keyframe(0f, 0.1f),    // At 0% velocity: spend 10x faster (very fragile)
            new Keyframe(0.2f, 0.3f),  // At 20% velocity: spend 3.3x faster
            new Keyframe(0.5f, 0.7f),  // At 50% velocity: spend 1.4x faster
            new Keyframe(1f, 1f)       // At 100% velocity: normal spend rate
        );
        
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
        /// Spends velocity capacity based on surface type, upgrades, and velocity fragility curve.
        /// Higher velocity = better preservation (less spend). Lower velocity = fragile (more spend).
        /// </summary>
        private void SpendVelocityCapacity()
        {
            if (velocityCapacity <= 0 || myProjectile.GetLaunchForceMagnitude <= 0) return;
            
            // Calculate how much velocity we have left relative to launch speed
            float velocityRatio = Mathf.Clamp01(velocityCapacity / myProjectile.GetLaunchForceMagnitude);
            
            // Sample the fragility curve - this determines how well we preserve velocity
            // At velocityRatio = 1 (full speed), curve value ~1.0 (well preserved, normal spend)
            // At velocityRatio = 0.1 (low speed), curve value ~0.1 (fragile, spend 10x faster)
            float preservationCoefficient = velocityPreservationCurve.Evaluate(velocityRatio);
            
            // Convert preservation coefficient to spend multiplier
            // preservationCoefficient = 1.0 → fragilityMultiplier = 1.0 (normal spend)
            // preservationCoefficient = 0.1 → fragilityMultiplier = 10.0 (spend 10x faster)
            float fragilityMultiplier = Mathf.Max(1f, 1f / Mathf.Max(0.01f, preservationCoefficient));
            
            float baseSpendRate;
            float surfaceMultiplier = 1f;
            
            if (isOnWater)
            {
                // Water: slower spending based on board upgrade
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                surfaceMultiplier = projectileController.GetWaterSpendMultiplier();
            }
            else if (isOnSand)
            {
                // Sand: faster spending, but board upgrade reduces penalty
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                surfaceMultiplier = projectileController.GetSandSpendMultiplier();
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
                surfaceMultiplier *= uphillMultiplier;
            }
            
            // Combine all multipliers: surface + fragility
            float finalSpendRate = baseSpendRate * surfaceMultiplier * fragilityMultiplier;
            
            float spendAmount = finalSpendRate * Time.fixedDeltaTime;
            velocityCapacity = Mathf.Max(0, velocityCapacity - spendAmount);
            
            // Debug visualization of fragility
            if (velocityRatio < 0.5f && fragilityMultiplier > 2f)
            {
                UpdateState($"Fragile! Ratio: {velocityRatio:P0} | Mult: {fragilityMultiplier:F1}x");
            }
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