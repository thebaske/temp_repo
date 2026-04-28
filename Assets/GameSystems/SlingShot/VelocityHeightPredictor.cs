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

        // Strategy pattern for AB testing velocity mechanics
        private IVelocityStrategy _velocityStrategy;
        private VelocityStrategyContext _strategyContext;

        // Pitch flight model state
        [Header("Pitch Flight State (Read Only)")]
        [SerializeField] private float currentPitchAngle;
        /// <summary> Whether the player is actively pitching (joystick Y beyond deadzone) </summary>
        public bool IsActivelyPitching { get; private set; }
        public float CurrentPitchAngle => currentPitchAngle;
        public SurfaceTypes LastState => lastSurface;
        [SerializeField] private float currentspentamount;
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            // Initialize velocity strategy based on AB test config
            if (gameplaySettings.activeVelocityMechanic == VelocityMechanicType.VelocitySpend)
                _velocityStrategy = new VelocitySpendStrategy();
            else
                _velocityStrategy = new DistanceEnvelopeStrategy();

            _strategyContext = new VelocityStrategyContext
            {
                Projectile = myProjectile,
                Predictor = this,
                GroundRaycaster = groundRaycaster,
                GameplaySettings = gameplaySettings
            };

            myProjectile.OnLaunched += () =>
            {
                velocityCapacity = myProjectile.GetLaunchForceMagnitude;
            };
            InjectorMaster.GetDependency<ProjectileController>(InjectProjectileControler);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private PlayFlowManagement playFlowManagement;
        private void InjectPlayFlow(PlayFlowManagement p)
        {
            playFlowManagement = p;

        }
        private void InjectProjectileControler(ProjectileController obj)
        {
            projectileController = obj;
            _strategyContext.Controller = obj;
        }

        public float VelocityCapacity()
        {
            return velocityCapacity + gainedVelocity;
        }

        public void SetVelocityCapacity(float newCapacity)
        {
            velocityCapacity = newCapacity;
        }

        public void ApplyBoostRecovery(float recoveryPercent)
        {
            float recovery = myProjectile.GetLaunchForceMagnitude * recoveryPercent;
            velocityCapacity = Mathf.Min(myProjectile.GetLaunchForceMagnitude, velocityCapacity + recovery);
        }

     /// <summary>
     /// Pitch is direction-only and produces a vertical AddForce. No velocity/capacity
     /// coupling, no stall, no soft height cap. Capacity is owned by the active velocity
     /// strategy (DistanceEnvelope/VelocitySpend).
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
            ApplyPitchPhysics();
        }
     private void ApplyPitchPhysics()
     {
         if (myProjectile.IsBoosting)
         {
             currentPitchAngle = 0f;
             IsActivelyPitching = false;
             myProjectile.VerticalVector = 0f;
             gainedVelocity = 0f;
             return;
         }
         var settings = gameplaySettings.velocityUsageSettings;
         float joystickY = OnScreenFloatingJoystick.JoystickValue.y;

         // Only apply pitch when airborne and not in forced descent state
         if (lastSurface != SurfaceTypes.Air || playFlowManagement.GetPlayerState() == PlayerState.AirBorne)
         {
             currentPitchAngle = 0f;
             IsActivelyPitching = false;
             gainedVelocity = 0f;
             myProjectile.VerticalVector = 0f;
             return;
         }

         bool pitching = Mathf.Abs(joystickY) > settings.pitchDeadzone;
         IsActivelyPitching = pitching;

         // Joystick Y=-1 → nose up, Y=+1 → nose down. Pitch angle is purely cosmetic
         // and used to size the vertical AddForce below; no velocity/height clamps.
         float maxAngle = pitching ? (joystickY < 0f ? settings.maxPitchAngle : settings.maxDiveAngle) : settings.maxPitchAngle;
         float targetPitch = pitching ? joystickY * maxAngle : 0f;
         float lerpSpeed = pitching ? (joystickY < 0f ? settings.pitchUpSpeed : settings.diveSpeed) : settings.pitchReturnSpeed;
         currentPitchAngle = Mathf.Lerp(currentPitchAngle, targetPitch, lerpSpeed * Time.fixedDeltaTime);

         myProjectile.VerticalVector = currentPitchAngle;
         gainedVelocity = 0f;

         // Map pitch directly to a vertical AddForce on the projectile rigidbody.
         // currentPitchAngle: negative = nose up, positive = nose down.
         // Normalize to [-1, +1] where +1 = full upward force, -1 = full downward.
         float divisor = Mathf.Max(0.01f, currentPitchAngle < 0f ? settings.maxPitchAngle : settings.maxDiveAngle);
         float verticalAxis = Mathf.Clamp(-currentPitchAngle / divisor, -1f, 1f);
         rb.AddForce(Vector3.up * (verticalAxis * settings.pitchVerticalForce), ForceMode.Acceleration);
     }
        /// <summary>
        /// Detects what surface the projectile is currently on
        /// </summary>
        private void DetectSurface()
        {
            UpdateSurface(groundRaycaster.Surface);
          
        }
       
        /// <summary>
        /// Delegates velocity capacity spending to the active strategy (AB test).
        /// </summary>
        private void SpendVelocityCapacity()
        {
            // Update context with current frame state
            _strategyContext.VelocityCapacity = velocityCapacity;
            _strategyContext.LaunchForceMagnitude = myProjectile.GetLaunchForceMagnitude;
            _strategyContext.CurrentSurface = lastSurface;
            _strategyContext.IsGrounded = groundRaycaster.IsGrounded;
            _strategyContext.IsBoosting = myProjectile.IsBoosting;
            _strategyContext.DeltaTime = Time.fixedDeltaTime;
            _strategyContext.CurrentSpeed = myProjectile.GetProjectileVelocity();

            _velocityStrategy.SpendVelocityCapacity(_strategyContext);

            // Read back modified capacity
            velocityCapacity = _strategyContext.VelocityCapacity;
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

            // Draw pitch direction when airborne
            if (lastSurface == SurfaceTypes.Air && Mathf.Abs(currentPitchAngle) > 1f)
            {
                Gizmos.color = currentPitchAngle > 0 ? Color.yellow : Color.green;
                Vector3 flatForward = new Vector3(rb.velocity.x, 0, rb.velocity.z).normalized;
                Vector3 pitchedDir = Quaternion.AngleAxis(-currentPitchAngle, Vector3.Cross(flatForward, Vector3.up)) * flatForward;
                Gizmos.DrawRay(transform.position, pitchedDir * 4f);
            }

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