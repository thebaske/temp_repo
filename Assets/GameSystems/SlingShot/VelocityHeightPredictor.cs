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
        [SerializeField] private bool isStalling;
        /// <summary> Whether the player is actively pitching (joystick Y beyond deadzone) </summary>
        public bool IsActivelyPitching { get; private set; }
        public float CurrentPitchAngle => currentPitchAngle;
        public bool IsStalling => isStalling;
        public float StallDriveMultiplier => gameplaySettings.velocityUsageSettings.stallDriveMultiplier;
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
            ApplyPitchPhysics();
        }
        public bool IsHoldingUp { get; private set; }
     /// <summary>
     /// Pitch-based energy exchange: nose up drains momentum capacity (trade speed for height),
     /// nose down recovers it (trade height for speed). Stall when capacity is too low.
     /// Stall acts as a "pitch lock" — while stalling, input is ignored (behaves as no-input)
     /// and the normal airborne drop curve takes over. Stall clears only when joystick is released.
     /// </summary>
     private void ApplyPitchPhysics()
     {
         if (myProjectile.IsBoosting)
         {
             // Clear stall so player isn't stall-locked after boost ends
             if (isStalling) isStalling = false;
             // Reset pitch state so drive force aims straight during boost
             currentPitchAngle = 0f;
             IsActivelyPitching = false;
             myProjectile.VerticalVector = 0f;
             gainedVelocity = 0f;
             return;
         }
         var settings = gameplaySettings.velocityUsageSettings;
         float joystickY = OnScreenFloatingJoystick.JoystickValue.y;
         float launchMag = myProjectile.GetLaunchForceMagnitude;
         float pitchRecoveryCap = _velocityStrategy.GetPitchRecoveryCap(_strategyContext);

         // Only apply pitch when airborne
         if (lastSurface != SurfaceTypes.Air || playFlowManagement.GetPlayerState() == PlayerState.AirBorne)
         {
             currentPitchAngle = 0f;
             IsActivelyPitching = false;
             gainedVelocity = 0f;

             // Exit stall when grounded
             if (isStalling) isStalling = false;
             myProjectile.VerticalVector = 0f;
             return;
         }

        
         // Deadzone check
         bool pitching = Mathf.Abs(joystickY) > settings.pitchDeadzone;

         // Capacity ratio — used for pitch-up limiting and stall
         float capacityRatio = launchMag > 0 ? velocityCapacity / launchMag : 0f;

         // --- STALL HANDLING ---
         // During stall, override input to a nose-down dive so the dino naturally
         // recovers speed by trading height. Stall clears when joystick is released.
         if (isStalling)
         {
             bool stillHoldingNoseUp = joystickY < -settings.pitchDeadzone;
             IsHoldingUp = stillHoldingNoseUp;
             if (!stillHoldingNoseUp)
             {
                 // Released input or switched to dive → exit stall, resume normal pitch
                 isStalling = false;
             }
             else
             {
                 // Override: treat as full dive so model pitches down and recovers
                 joystickY = 1f;
                 pitching = true;
             }
         }
         else
         {
             // Enter stall: depleted capacity AND actively holding nose up
             bool holdingNoseUp = joystickY < -settings.pitchDeadzone;
             if (capacityRatio < settings.stallThreshold && holdingNoseUp)
             {
                 isStalling = true;
                 // Override to dive immediately
                 joystickY = 1f;
                 pitching = true;
                 TrackValue.TrackDynamic("PitchState", $"STALL(enter) cap:{velocityCapacity:F0}");
             }
         }

         IsActivelyPitching = pitching;

         // Limit nose-up angle based on remaining capacity: full angle when far from stall,
         // fades to 0 as capacity approaches stallThreshold so the dino levels out before stalling.
         float pitchUpAllowance = Mathf.Clamp01((capacityRatio - settings.stallThreshold) / settings.pitchAngleFadeRange);
         float effectiveMaxPitchAngle = settings.maxPitchAngle * pitchUpAllowance;

         // Soft height ceiling: fade pitch-up as player approaches max height
         float currentHeight = rb.position.y - myProjectile.LaunchYPosition;
         float maxHeight = projectileController.GetMaxHeight();
         float fadeStart = maxHeight * gameplaySettings.projectileSettings.heightFadeStartPercent;
         float heightFactor = 1f;
         if (currentHeight > fadeStart && maxHeight > fadeStart)
         {
             heightFactor = 1f - Mathf.Clamp01((currentHeight - fadeStart) / (maxHeight - fadeStart));
         }
         effectiveMaxPitchAngle *= heightFactor;

         // Map joystick directly to pitch angle (forces already correct in ProjectileDriver)
         // Joystick Y=-1 → nose up (climb, capped by effectiveMaxPitchAngle)
         // Joystick Y=+1 → nose down (dive, capped by maxDiveAngle)
         float maxAngle = pitching ? (joystickY < 0f ? effectiveMaxPitchAngle : settings.maxDiveAngle) : effectiveMaxPitchAngle;
         float targetPitch = pitching ? joystickY * maxAngle : 0f;
         float lerpSpeed = pitching ? (joystickY < 0f ? settings.pitchUpSpeed : settings.diveSpeed) : settings.pitchReturnSpeed;
         currentPitchAngle = Mathf.Lerp(currentPitchAngle, targetPitch, lerpSpeed * Time.fixedDeltaTime);

         // Pitch intensity normalized 0-1 for curve evaluation (use the correct max for current direction)
         float activeMax = currentPitchAngle < 0f ? Mathf.Max(0.01f, effectiveMaxPitchAngle) : settings.maxDiveAngle;
         float pitchIntensity = Mathf.Abs(currentPitchAngle) / activeMax;

         // Normal pitch handling (including right after exiting stall by releasing input)
         if (currentPitchAngle < 0f) // Nose up — drain capacity
         {
             float curveMultiplier = settings.pitchDrainCurve.Evaluate(pitchIntensity);
             float drain = settings.pitchDrainRate * curveMultiplier * Time.fixedDeltaTime;
             velocityCapacity = Mathf.Max(0f, velocityCapacity - drain);
         }
         else // Level or nose down — recover capacity from any downward velocity
         {
             float downwardSpeed = Mathf.Max(0f, -rb.velocity.y);
             float downwardFactor = Mathf.Clamp01(downwardSpeed / 20f);

             if (currentPitchAngle > 0f)
             {
                 // Active nose down: full recovery rate scaled by pitch curve + fall speed
                 float curveMultiplier = settings.pitchRecoveryCurve.Evaluate(pitchIntensity);
                 float recovery = settings.pitchRecoveryRate * curveMultiplier * (0.3f + 0.7f * downwardFactor) * Time.fixedDeltaTime;
                 velocityCapacity = Mathf.Min(pitchRecoveryCap, velocityCapacity + recovery);
             }
             else if (downwardSpeed > 0.5f)
             {
                 // Neutral/level but falling — passive recovery purely from fall speed
                 float recovery = settings.pitchRecoveryRate * 0.5f * downwardFactor * Time.fixedDeltaTime;
                 velocityCapacity = Mathf.Min(pitchRecoveryCap, velocityCapacity + recovery);
             }
         }

         // Normal pitch: set VerticalVector for ProjectileDriver to use as pitch-rotated force
         // VerticalVector is used in ProjectileDriver to rotate the drive direction
         myProjectile.VerticalVector = currentPitchAngle;
         gainedVelocity = 0f; // No longer using instant offset — capacity changes handle everything

         TrackValue.TrackDynamic("PitchState", $"Pitch:{currentPitchAngle:F1}° Cap:{velocityCapacity:F0} Stall:{isStalling}");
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
                Gizmos.color = isStalling ? Color.red : (currentPitchAngle > 0 ? Color.yellow : Color.green);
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