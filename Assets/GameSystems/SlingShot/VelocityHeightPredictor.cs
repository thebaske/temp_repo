using System;
using System.Collections;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using ES3Types;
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
        [SerializeField] private float forcePitch;
        /// <summary> Whether the player is actively pitching (joystick Y beyond deadzone) </summary>
        public bool IsActivelyPitching { get; private set; }
        public float CurrentPitchAngle => currentPitchAngle;
        public SurfaceTypes LastState => lastSurface;

        // Flight budget state
        [Header("Flight Budget (Read Only)")]
        [SerializeField] private float flightDistanceBudget;
        [SerializeField] private float flightDistanceFlown;
        [SerializeField] private float flightStartY;
        [SerializeField] private float currentFlightHeightBudget;
        [SerializeField] private float currentFlightHeightAboveStart;
        [SerializeField] private float currentSpeedFactor;
        [SerializeField] private float currentDistanceFactor;
        private SurfaceTypes prevSurface;
        private float launchSpeedSnapshot;

        public float FlightDistanceBudget => flightDistanceBudget;
        public float FlightDistanceFlown => flightDistanceFlown;
        public float FlightDistanceRemaining => Mathf.Max(0f, flightDistanceBudget - flightDistanceFlown);
        public bool IsFlightDistanceExhausted => flightDistanceBudget > 0f && flightDistanceFlown >= flightDistanceBudget;
        public float CurrentFlightHeightBudget => currentFlightHeightBudget;
        public float CurrentFlightHeightAboveStart => currentFlightHeightAboveStart;
        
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
                launchSpeedSnapshot = myProjectile.GetLaunchForceMagnitude;
                flightDistanceFlown = 0f;
                flightStartY = rb != null ? rb.position.y : 0f;
                prevSurface = lastSurface;
                if (projectileController != null)
                    flightDistanceBudget = projectileController.GetGlideDistanceBudget();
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
        /// Mirrors the ground→air reset for booster activation. When a booster fires
        /// mid-air (especially on a downward trajectory), the existing flight state
        /// (exhausted budget, accumulated downward force, fully-ramped exhaustion press,
        /// stale flightStartY) fights against the booster's upward impulse and the
        /// player ends up accelerating toward the ground instead of being lifted. This
        /// gives the booster a fresh lease — same as if the player had touched ground
        /// and re-launched.
        /// </summary>
        public void ResetFlightStateForBoost()
        {
            flightStartY = rb != null ? rb.position.y : flightStartY;
            flightDistanceFlown = 0f;
            if (projectileController != null)
                flightDistanceBudget = projectileController.GetGlideDistanceBudget();
            downwardAccumulation = 0f;
            exhaustionForceRamp = 0f;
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
                OnScreenFloatingJoystick.UpwardInputDamper = 1f;
                return;
            }
            if(Time.time - myProjectile.GetLaunchTimestamp < 1f)
            {
                OnScreenFloatingJoystick.UpwardInputDamper = 1f;
                return;
            }

            DetectSurface();
            if (!myProjectile.IsLaunched || myProjectile.HasCrashed)
            {
                OnScreenFloatingJoystick.UpwardInputDamper = 1f;
                return;
            }
            SpendVelocityCapacity();
            ApplySlopeVelocityBonus();
            TickFlightBudget();
            ApplyPitchPhysics();
        }

     private float downwardAccumulation = 0;
        private float exhaustionForceRamp = 0f;
        /// <summary>
        /// Unified dynamic flight ceiling. The ceiling is recomputed every frame as
        /// GetMaxHeight() × min(speedFactor, distanceFactor). Speed factor collapses as
        /// velocityCapacity approaches ceilingSpeedFloorPercent × launchSpeed; distance
        /// factor presses down past ceilingDistancePressStartPercent of the per-flight
        /// budget. Ceiling drives the upward-input damper (so player can't climb beyond
        /// it) and an above-ceiling downward press (so the player descends with the
        /// shrinking ceiling and can't fly forever).
        /// </summary>
        private void TickFlightBudget()
        {
            // Ground→air transition: reset per-flight state (start Y, distance flown, budget).
            if (lastSurface == SurfaceTypes.Air && prevSurface != SurfaceTypes.Air)
            {
                flightStartY = rb.position.y;
                flightDistanceFlown = 0f;
                if (projectileController != null)
                    flightDistanceBudget = projectileController.GetGlideDistanceBudget();
            }
            prevSurface = lastSurface;

            // While boosting: track flightStartY to current position so the player can climb
            // freely without hitting the ceiling system. When boost ends, the new altitude
            // becomes the new ceiling baseline — no jarring snap-back-down transition.
            if (myProjectile.IsBoosting)
            {
                flightStartY = rb.position.y;
            }

            // Accumulate per-flight horizontal distance flown
            if (lastSurface == SurfaceTypes.Air)
            {
                Vector3 v = rb.velocity;
                float horizMag = new Vector2(v.x, v.z).magnitude;
                flightDistanceFlown += horizMag * Time.fixedDeltaTime;
            }

            currentFlightHeightAboveStart = rb.position.y - flightStartY;

            // === Dynamic ceiling ===
            var pSettings = gameplaySettings.projectileSettings;
            float speedRatio = launchSpeedSnapshot > 0.01f
                ? velocityCapacity / launchSpeedSnapshot
                : 1f;
            currentSpeedFactor = Mathf.InverseLerp(pSettings.ceilingSpeedFloorPercent, 1f, speedRatio);

            float distanceProgress = flightDistanceBudget > 0.01f
                ? flightDistanceFlown / flightDistanceBudget
                : 0f;
            currentDistanceFactor = 1f - Mathf.InverseLerp(pSettings.ceilingDistancePressStartPercent, 1f, distanceProgress);

            float maxHeight = projectileController != null ? projectileController.GetMaxHeight() : 0f;
            currentFlightHeightBudget = maxHeight * Mathf.Min(currentSpeedFactor, currentDistanceFactor);

            // === Input damper (upward pitch input fades to 0 as we approach ceiling) ===
            if (lastSurface == SurfaceTypes.Air)
            {
                float heightProgress = currentFlightHeightBudget > 0.01f
                    ? Mathf.Clamp01(currentFlightHeightAboveStart / currentFlightHeightBudget)
                    : 1f; // ceiling collapsed to 0 → fully damp
                OnScreenFloatingJoystick.UpwardInputDamper = 1f - heightProgress;
            }
            else
            {
                OnScreenFloatingJoystick.UpwardInputDamper = 1f;
            }

            // === Above-ceiling downward press ===
            // Once the ceiling has dropped past the player (e.g. fast envelope contraction
            // late in a run), gravity alone is too slow to bring them back below. A small
            // downward acceleration scaled by overshoot snaps the descent back into pace.
            // Past 100% of the per-flight distance budget the press goes unconditional —
            // bypasses the overshoot gate so cliff-launched flights below flightStartY are
            // still forced down until ground contact.
            // Skipped entirely during boost — distance-exhaustion press would fire even with
            // flightStartY tracked to current position, since it's height-independent.
            if (lastSurface == SurfaceTypes.Air && !myProjectile.IsBoosting)
            {
                if (IsFlightDistanceExhausted)
                {
                    // Force ramp: grows 0→1 over time so the moment exhaustion triggers we
                    // don't slam full aboveCeilingDownwardPress on the player. Without this
                    // the force snaps from whatever the else-branch was applying (often 0
                    // when the player wasn't above ceiling yet) straight up to 30 m/s² on
                    // a single frame — felt as a sudden downward kick.
                    exhaustionForceRamp = Mathf.MoveTowards(exhaustionForceRamp, 1f,
                        pSettings.exhaustionForceRampSpeed * Time.deltaTime);

                    downwardAccumulation += Time.deltaTime * pSettings.airdropAccumulationSpeed;
                    float force = (pSettings.aboveCeilingDownwardPress + downwardAccumulation) * exhaustionForceRamp;
                    rb.AddForce(Vector3.down * force, ForceMode.Acceleration);
                    
                    // if (rb.velocity.y > 0f)
                    // {
                    //     Vector3 v = rb.velocity;
                    //     v.y = 0f;
                    //     rb.velocity = v;
                    // }
                    OnScreenFloatingJoystick.UpwardInputDamper = 0f;

                }
                else
                {
                    float overshoot = currentFlightHeightAboveStart - currentFlightHeightBudget;
                    if (overshoot > 0f && pSettings.aboveCeilingPressFullOvershoot > 0.01f)
                    {
                        float overshootRatio = Mathf.Clamp01(overshoot / pSettings.aboveCeilingPressFullOvershoot);
                        rb.AddForce(Vector3.down * (pSettings.aboveCeilingDownwardPress * overshootRatio),
                            ForceMode.Acceleration);
                    }

                    downwardAccumulation = 0f;
                    exhaustionForceRamp = 0f;
                }
            }
        }
     private void ApplyPitchPhysics()
     {
         var settings = gameplaySettings.velocityUsageSettings;
         float joystickY = OnScreenFloatingJoystick.JoystickValue.y;

         // Only apply pitch when airborne and not in forced descent state.
         // Bypassed during boost so the player has immediate pitch authority from the
         // moment boost starts — otherwise ground-triggered boosts stay gated for most
         // of the boost duration while surface/state catch up (Surfing → AirBorne → Flying).
         if (!myProjectile.IsBoosting && (lastSurface != SurfaceTypes.Air || playFlowManagement.GetPlayerState() == PlayerState.AirBorne))
         {
             currentPitchAngle = 0f;
             forcePitch = 0f;
             IsActivelyPitching = false;
             gainedVelocity = 0f;
             myProjectile.VerticalVector = 0f;
             return;
         }

         bool pitching = Mathf.Abs(joystickY) > settings.pitchDeadzone;
         IsActivelyPitching = pitching;

         // Joystick Y=-1 → nose up (climb), Y=+1 → nose down (dive). Upward input has
         // already been dampened at the source (OnScreenFloatingJoystick.UpwardInputDamper)
         // based on flight height progress, so no angle-side clamping needed here.
         float maxAngle = pitching ? (joystickY < 0f ? settings.maxPitchAngle : settings.maxDiveAngle) : settings.maxPitchAngle;
         float targetPitch = pitching ? joystickY * maxAngle : 0f;
         float lerpSpeed = pitching ? (joystickY < 0f ? settings.pitchUpSpeed : settings.diveSpeed) : settings.pitchReturnSpeed;
         currentPitchAngle = Mathf.Lerp(currentPitchAngle, targetPitch, lerpSpeed * Time.fixedDeltaTime);

         myProjectile.VerticalVector = currentPitchAngle;
         gainedVelocity = 0f;

         // Force lerp is decoupled from currentPitchAngle's slow visual return. While
         // the player is actively pitching, force tracks the same active speed as the
         // visual (matching ramp-up). When NOT pitching — joystick released OR upward
         // input dampened to ~0 by the height-ceiling system — force snaps to 0 at
         // pitchForcedReturnSpeed so AddForce doesn't keep applying long after input
         // has effectively ended.
         float forceLerpSpeed = pitching ? lerpSpeed : settings.pitchForcedReturnSpeed;
         forcePitch = Mathf.Lerp(forcePitch, targetPitch, forceLerpSpeed * Time.fixedDeltaTime);

         // Map pitch directly to a vertical AddForce. Magnitude tracks velocityCapacity
         // but clamped to settings.pitchVerticalForceMinMax — floor ensures slow players
         // still have lift authority, ceiling caps over-pitch at high upgrades.
         float divisor = Mathf.Max(0.01f, forcePitch < 0f ? settings.maxPitchAngle : settings.maxDiveAngle);
         float verticalAxis = Mathf.Clamp(-forcePitch / divisor, -1f, 1f);
         float pitchForceMagnitude = Mathf.Clamp(velocityCapacity,
             settings.pitchVerticalForceMinMax.x,
             settings.pitchVerticalForceMinMax.y);
         rb.AddForce(Vector3.up * (verticalAxis * pitchForceMagnitude), ForceMode.Acceleration);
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
            _strategyContext.playerState = playFlowManagement.GetPlayerState();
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