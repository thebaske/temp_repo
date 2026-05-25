using System;
using BasicTools.InjectorMaster;
using GameSystems;
using GameSystems.SlingShot;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    [Flags]
    public enum FlyCondition
    {
        GroundDistance    = 0,
        Cliffs            = 1 << 0,
        JumpPads          = 1 << 1,
        Booster           = 1 << 2,
        Geysers           = 1 << 3,
    }

    public enum BoostSourceType
    {
        None,
        JumpPad,
        Booster,
        Geyser
    }

    [DefaultExecutionOrder(-50)]
    public class PlayerStateConditionChecker : MonoBehaviour
    {
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private Projectile projectile;

        [SerializeField] private FlyCondition flyCondition;
        [SerializeField] private float cliffDistanceCriteria;

        private ProjectileController projectileController;
        private PlayFlowManagement playFlow;

        private bool _flyLatched;
        private bool _wasBoosting;
        private bool _wasLaunching;

        private void Awake()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(pfm => playFlow = pfm);
            InjectorMaster.GetDependency<ProjectileController>(pc => projectileController = pc);
        }

        private void FixedUpdate()
        {
            if (!projectile.IsLaunched) return;
            if (playFlow == null || projectileController == null) return;

            if (projectile.HasCrashed)
            {
                _flyLatched = false;
                playFlow.SetPlayerState(PlayerState.Crashed);
                UpdateBoosting();
                return;
            }

            float launchTime = projectileController.GetUpliftLaunchTime();
            bool isLaunching = Time.time - projectile.GetLaunchTimestamp < launchTime;

            if (isLaunching)
            {
                _flyLatched = false;
                _wasLaunching = true;
                playFlow.SetPlayerState(PlayerState.Launching);
                UpdateBoosting();
                return;
            }

            // Launch just ended while still airborne → latch into Flying
            if (_wasLaunching && !groundRaycaster.IsGrounded)
            {
                _flyLatched = true;
            }
            _wasLaunching = false;

            // EXIT from flying: always IsGrounded
            if (groundRaycaster.IsGrounded)
            {
                _flyLatched = false;
                playFlow.SetPlayerState(PlayerState.Surfing);
                UpdateBoosting();
                return;
            }
            
            

            // Already latched into flying — persist until grounded
            if (_flyLatched)
            {
                playFlow.SetPlayerState(PlayerState.Flying);
                UpdateBoosting();
                return;
            }

            // Evaluate entry conditions for Flying
            if (EvaluateFlyEntry())
            {
                _flyLatched = true;
                playFlow.SetPlayerState(PlayerState.Flying);
            }
            else
            {
                // Airborne but fly condition not yet met (gap state)
                playFlow.SetPlayerState(PlayerState.AirBorne);
            }

            UpdateBoosting();
        }

        private bool EvaluateFlyEntry()
        {
            // Default: GroundDistance (flyCondition == 0)
            // Fly as soon as not grounded (we already know IsGrounded is false here)
            if (flyCondition == 0)
                return true;

            // Cliffs: ground distance exceeds cliff criteria
            if ((flyCondition & FlyCondition.Cliffs) != 0)
            {
                if (groundRaycaster.GroundDistance > cliffDistanceCriteria)
                    return true;
            }

            // Boost-ended conditions: detect IsBoosting transition true → false
            bool boostJustEnded = _wasBoosting && !projectile.IsBoosting;
            if (projectile.IsBoosting)
            {
                return true;
            }
            if (boostJustEnded)
            {
                if ((flyCondition & FlyCondition.JumpPads) != 0
                    && projectile.LastBoostSource == BoostSourceType.JumpPad)
                    return true;

                if ((flyCondition & FlyCondition.Booster) != 0
                    && projectile.LastBoostSource == BoostSourceType.Booster)
                    return true;

                if ((flyCondition & FlyCondition.Geysers) != 0
                    && projectile.LastBoostSource == BoostSourceType.Geyser)
                    return true;
            }

            return false;
        }

        private void UpdateBoosting()
        {
            _wasBoosting = projectile.IsBoosting;
        }
    }
}
