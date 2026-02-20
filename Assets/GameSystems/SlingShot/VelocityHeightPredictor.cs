using System;
using System.Collections;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems.OnScreenJoystick;
using UnityEngine;

namespace GameSystems.SlingShot
{
    [RequireComponent(typeof(Rigidbody))]
    public class VelocityHeightPredictor: MonoBehaviour
    {
        // [Header("Surface Layers")]
        // public LayerMask groundLayer;
        // public LayerMask waterLayer;
        // public LayerMask sandLayer;
        [SerializeField] private GameplaySettings gameplaySettings;
               
        [Header("References")]
        [SerializeField] private Projectile myProjectile;
        [SerializeField] private ProjectileController projectileController;
        [SerializeField] private GroundRaycaster groundRaycaster;
        // Private
        private Rigidbody rb;
        [TrackValue][SerializeField]private float velocityCapacity;
        [SerializeField] private float gainedVelocity = 0f;
        [SerializeField] private SurfaceTypes lastSurface;
      
        [SerializeField] private float currentspentamount;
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
            return velocityCapacity + gainedVelocity;
        }

        public void SetVelocityCapacity(float newCapacity)
        {
            velocityCapacity = newCapacity;
        }
       
     /// <summary>
     /// based on the angle of the model, we either take or add to velocity capacity, and we either increase or decrease upward vector force in projectile, so there shoudl be vectorup force if boost
     /// if going upward but this will reduce final speed capacity and will feel like slowdown, and if we move downward that will increase the velocity capacity and we'll be moving downward if gliding forward all good
     /// but airdrop will take over vithout vertical input force... 
     /// </summary>
        void FixedUpdate()
        {
            if (!myProjectile.IsLaunched)
            {
                //HeightCorrectionOnLaunch();
                return;
            }
            if(Time.time - myProjectile.GetLaunchTimestamp < 1f)
            {
                //HeightCorrectionOnLaunch();
                return;
            }
            DetectSurface();
            //CalculateSlope();
            if (!myProjectile.IsLaunched || myProjectile.HasCrashed) return;
            SpendVelocityCapacity();
            ApplySlopeVelocityBonus();
            MeasureDiveAngle();
        }

     private void MeasureDiveAngle()
     {
         
         float forceRemapped = BTools.RemapValues(-1f, 1f, gameplaySettings.velocityUsageSettings.minMaxDiveBoost,
             -gameplaySettings.velocityUsageSettings.minMaxDiveBoost * 5, OnScreenFloatingJoystick.JoystickValue.y);
         TrackValue.TrackDynamic("DiveForce", forceRemapped.ToString("F"));
         myProjectile.VerticalVector = forceRemapped;
         float maxMin = myProjectile.GetLaunchForceMagnitude * 0.5f;
         gainedVelocity = BTools.RemapValues(-1f, 1f, -maxMin, maxMin, OnScreenFloatingJoystick.JoystickValue.y);
         
         // if (OnScreenFloatingJoystick.JoystickValue.y > 0.2f )
         // {
         //     velocityCapacity = Mathf.Lerp(velocityCapacity, 0f,
         //     gameplaySettings.velocityUsageSettings.verticalForwardExchangeRatioSpeed * Time.deltaTime);
         //     velocityCapacity = Mathf.Clamp(velocityCapacity, 50, myProjectile.GetLaunchForceMagnitude);
         // }
         // else if (OnScreenFloatingJoystick.JoystickValue.y < -0.2f)
         // {
         //     velocityCapacity = Mathf.Lerp(velocityCapacity, myProjectile.GetLaunchForceMagnitude * 1.5f,
         //         gameplaySettings.velocityUsageSettings.verticalForwardExchangeRatioSpeed * Time.deltaTime);
         // }
         
         //while it goes up it spends up the velocity, if you overdo the angle it drops even further to minimum air capacity, but no force  upwards, so we must treat 
         //velocity capacity to fuel the upward force, meaning that upward force momentum will be spent based on velocity capacity, percentage or something, so if you spend it it would simply start falling downward
         //you can regenerate it by diving all this based on the joystick vertical input to simulate the glider flight
         //velocityCapacity = Mathf.Lerp(velocityCapacity, myProjectile.GetLaunchForceMagnitude - forceRemapped,
           //  gameplaySettings.velocityUsageSettings.verticalForwardExchangeRatioSpeed * Time.deltaTime);
     }
        /// <summary>
        /// Detects what surface the projectile is currently on
        /// </summary>
        private void DetectSurface()
        {
            UpdateSurface(groundRaycaster.Surface);
          
        }
       
        [TrackValue]private float spendAmount = 0;
        [TrackValue][SerializeField] private float fragilityMultiplier;
        /// <summary>
        /// Spends velocity capacity based on surface type, upgrades, and velocity fragility curve.
        /// Higher velocity = better preservation (less spend). Lower velocity = fragile (more spend).
        /// </summary>
        private void SpendVelocityCapacity()
        {
            if (velocityCapacity <= 0 || myProjectile.GetLaunchForceMagnitude <= 0) return;
            
            // Calculate how much velocity we have left relative to launch speed
            float velocityRatio =
                BTools.RemapValues(myProjectile.GetLaunchForceMagnitude, 0f, 0f, 1f, velocityCapacity);
          
            float preservationCoefficient = gameplaySettings.velocityUsageSettings.velocityPreservationCurve.Evaluate(velocityRatio);
         
            fragilityMultiplier = Mathf.Max(1f, 1f / Mathf.Max(0.01f, preservationCoefficient));
            
            float baseSpendRate;
            float surfaceMultiplier = 1f;
            
            if (lastSurface == SurfaceTypes.Water)
            {
                // Water: slower spending based on board upgrade
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                surfaceMultiplier = projectileController.GetWaterSpendRate();
            }
            else if (lastSurface == SurfaceTypes.Sand)
            {
                // Sand: faster spending, but board upgrade reduces penalty
                baseSpendRate = projectileController.GetBaseVelocitySpendRate();
                surfaceMultiplier = projectileController.GetSandSpendRate();
            }
            else
            {
                // Airborne: preserve velocity (no spending), drop is handled by ProjectileDriver
                baseSpendRate = 0f;
                if (velocityCapacity > 55)
                {
                    surfaceMultiplier = projectileController.GetAirSpend();
                    TrackValue.TrackDynamic("AirSpend", surfaceMultiplier.ToString("F"), this);
                }
            }
            
            // Uphill slopes spend velocity faster
            if (groundRaycaster.GetSlopeAngle > 5f)
            {
                float uphillMultiplier = projectileController.GetUphillSlopeRate();
                surfaceMultiplier *= uphillMultiplier;
            }
            
            // Combine all multipliers: surface + fragility
            float finalSpendRate = (baseSpendRate + surfaceMultiplier) * fragilityMultiplier;
            currentspentamount = finalSpendRate;
            spendAmount = finalSpendRate * Time.fixedDeltaTime;
            velocityCapacity = Mathf.Max(0, velocityCapacity - spendAmount);
            
            // Debug visualization of fragility
            if (velocityRatio < 0.5f && fragilityMultiplier > 2f)
            {
                //UpdateState($"Fragile! Ratio: {velocityRatio:P0} | Mult: {fragilityMultiplier:F1}x");
            }
        }
        
        /// <summary>
        /// Applies velocity bonus/penalty based on slope (percentage based)
        /// </summary>
        private void ApplySlopeVelocityBonus()
        {
            if (lastSurface == SurfaceTypes.Air) return;
            
            if (Mathf.Abs(groundRaycaster.GetSlopeAngle) < 2f) return;
            
            Vector3 flatDir = new Vector3(rb.velocity.x, 0, rb.velocity.z).normalized;
            
            if (groundRaycaster.GetSlopeAngle < -5f)
            {
                // Downhill - add percentage bonus to current speed
                float boostPercent = gameplaySettings.velocityUsageSettings.downhillBoostPercent * (Mathf.Abs(groundRaycaster.GetSlopeAngle) / gameplaySettings.velocityUsageSettings.maxSlopeAngle);
                float boostAmount = rb.velocity.magnitude * boostPercent * Time.fixedDeltaTime;
                rb.velocity += flatDir * boostAmount;
                
                //UpdateState($"Downhill Boost: +{boostPercent:P0}");
            }
            else if (groundRaycaster.GetSlopeAngle > 5f)
            {
                // Uphill - penalty is already handled by faster velocity spending
                // But we can also reduce velocity slightly here
                float penaltyPercent = gameplaySettings.velocityUsageSettings.uphillPenaltyPercent * (groundRaycaster.GetSlopeAngle / gameplaySettings.velocityUsageSettings.maxSlopeAngle);
                float penaltyAmount = rb.velocity.magnitude * penaltyPercent * Time.fixedDeltaTime;
                rb.velocity -= flatDir * penaltyAmount;
                
                //UpdateState($"Uphill Penalty: -{penaltyPercent:P0}");
            }
        }
        /// <summary>
        /// Gets what surface the projectile is currently on
        /// </summary>
        public SurfaceTypes GetCurrentSurface()
        {
            return lastSurface;
        }

        private void UpdateSurface(SurfaceTypes newSurface)
        {
            if (newSurface != lastSurface)
            {
                lastSurface = newSurface;
            }
        }
        // private void UpdateState(string newState)
        // {
        //     if (newState != lastState)
        //     {
        //         Debug.Log($"[VelocityPredictor] {newState} | Capacity: {velocityCapacity:F1} | Slope: {groundRaycaster.GetSlopeAngle:F1}°");
        //         lastState = newState;
        //     }
        // }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || rb == null) return;

            // Visualize velocity capacity
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, rb.velocity.normalized * 3f);
            
            // Draw slope direction
            if (Mathf.Abs(groundRaycaster.GetSlopeAngle) > 2f)
            {
                Gizmos.color = groundRaycaster.GetSlopeAngle < 0 ? Color.green : Color.red;
                Vector3 slopeDir = Quaternion.Euler(0, 0, groundRaycaster.GetSlopeAngle) * transform.forward;
                Gizmos.DrawRay(transform.position, slopeDir * 2f);
            }
        }
    }

}