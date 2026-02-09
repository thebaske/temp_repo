using System;
using System.Collections;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using BasicTools.InjectorMaster;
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

        [SerializeField] private float heightFloatOffset;
        [Header("Velocity Preservation Curve")]
        [Tooltip(
            "Curve defining how velocity preservation changes based on current speed.\nX: Velocity ratio (0-1, where 1 = initial launch speed)\nY: Preservation coefficient (1 = normal spend, 0 = max spend)\nExample: At high speed (X=1), Y should be ~1 (preserve well). At low speed (X=0.1), Y should be ~0.2 (spend fast)")]
        public AnimationCurve velocityPreservationCurve;
        
        [Header("References")]
        [SerializeField] private Projectile myProjectile;
        [SerializeField] private ProjectileController projectileController;
        
        // Private
        private Rigidbody rb;
        [TrackValue][SerializeField]private float velocityCapacity;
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
            InjectorMaster.GetDependency<ProjectileController>(InjectProjectileControler);
        }

        private void InjectProjectileControler(ProjectileController obj)
        {
            projectileController = obj;
        }

        public float VelocityCapacity()
        {
            return velocityCapacity;
        }

        public void SetLaunchSpeed(float magnitude)
        {
            velocityCapacity = magnitude;
        }

        // private void HeightCorrectionOnLaunch()
        // {
        //     float forwardStep = 6f; // Increased forward look-ahead to bridge gaps/curves
        //     float hoverOffset = 1.25f;
        //     LayerMask combinedMask = groundLayer | waterLayer | sandLayer;
        //
        //     // 1. Find the ground point far ahead in the direction we are currently moving
        //     Vector3 moveDir = rb.velocity.normalized;
        //     if (moveDir.sqrMagnitude < 0.001f) moveDir = transform.forward; // Fallback if stationary
        //
        //     Vector3 futurePos = transform.position + (moveDir * forwardStep);
        //     Vector3 rayOrigin = futurePos + Vector3.up * 10f; // High origin to catch steep ramps
        //     Debug.DrawRay(rayOrigin, Vector3.down * 30f, Color.magenta, 2f);
        //     if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 30f, groundLayer))
        //     {
        //         // 2. Define the "Slope Path"
        //         // We target the hit point (adjusted for our offset)
        //         Vector3 targetPoint = hit.point + (Vector3.up * hoverOffset);
        //         Vector3 directionToHit = (targetPoint - transform.position).normalized;
        //
        //         // 3. Preserve Magnitude, Update Direction
        //         // We strictly set the velocity to point at the future ground point
        //         float currentSpeed = rb.velocity.magnitude;
        //         rb.velocity = directionToHit * currentSpeed;
        //         Debug.DrawRay(hit.point, Vector3.right, Color.black, 2f);
        //         Debug.DrawRay(hit.point, Vector3.left, Color.black, 2f);
        //         Debug.DrawRay(hit.point, Vector3.forward, Color.black, 2f);
        //         Debug.DrawRay(hit.point, Vector3.back, Color.black, 2f);
        //     }
        // }
        private void HeightCorrectionOnLaunch()
        {
            float lookAheadDistance = 3f; // Distance to look ahead for slope calculation
            LayerMask combinedMask = groundLayer | waterLayer | sandLayer;

            // 1. Get current speed to preserve it later
            float currentSpeed = rb.velocity.magnitude;
            //if (currentSpeed < 0.01f) return;

            // 2. Raycast 1: Directly below the object to find the start of the slope
            RaycastHit currentPosHit;
            Vector3 currentRayOrigin = transform.position + Vector3.up * 5f; // Start high to ensure we hit
            bool hitCurrent = Physics.Raycast(currentRayOrigin, Vector3.down, out currentPosHit, 15f, combinedMask);
            Debug.DrawRay(currentPosHit.point, Vector3.right, Color.black, 2f);
                    Debug.DrawRay(currentPosHit.point, Vector3.left, Color.black, 2f);
                    Debug.DrawRay(currentPosHit.point, Vector3.forward, Color.black, 2f);
                    Debug.DrawRay(currentPosHit.point, Vector3.back, Color.black, 2f);
            //3. Raycast 2: Forward position to find the end of the slope
            RaycastHit forwardPosHit;
            Vector3 forwardDir = rb.velocity.normalized;
            Vector3 forwardRayOrigin = (transform.position + forwardDir * lookAheadDistance) + Vector3.up * 5f;
            bool hitForward = Physics.Raycast(forwardRayOrigin, Vector3.down, out forwardPosHit, 15f, combinedMask);
            Debug.DrawRay(forwardPosHit.point, Vector3.right, Color.yellow, 2f);
            Debug.DrawRay(forwardPosHit.point, Vector3.left, Color.yellow, 2f);
            Debug.DrawRay(forwardPosHit.point, Vector3.forward, Color.yellow, 2f);
            Debug.DrawRay(forwardPosHit.point, Vector3.back, Color.yellow, 2f);
            // 4. Calculate Direction and Apply
            if (hitCurrent && hitForward)
            {
                // This creates a vector that perfectly matches the terrain inclination between the two points
                Vector3 slopeDirection = (forwardPosHit.point - currentPosHit.point).normalized;

                // Redirect velocity along this slope, strictly preserving magnitude
                rb.velocity = slopeDirection * currentSpeed;
                rb.transform.position = new Vector3(rb.transform.position.x, currentPosHit.point.y + heightFloatOffset,
                    rb.transform.position.z);
                // Debug visualization
                Debug.DrawLine(currentPosHit.point, forwardPosHit.point, Color.green * 50, 10f);
            }
        }
        void FixedUpdate()
        {
            if (!myProjectile.IsLaunched)
            {
                HeightCorrectionOnLaunch();
            }
            else if(Time.time - myProjectile.GetLaunchTimestamp < 3)
            {
                HeightCorrectionOnLaunch();
            }
            DetectSurface();
            CalculateSlope();
            if (!myProjectile.IsLaunched || myProjectile.HasCrashed) return;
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