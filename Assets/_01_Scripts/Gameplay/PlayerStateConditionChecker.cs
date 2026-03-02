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
        //Passive           = 1 << 4
    }
    [DefaultExecutionOrder(-50)]
    public class PlayerStateConditionChecker : MonoBehaviour
    {
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private Projectile projectile;

        [SerializeField]private FlyCondition flyCondition;
        [SerializeField] float cliffDistanceCriteria;

        private ProjectileController projectileController;
        private PlayFlowManagement playFlow;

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
                playFlow.SetPlayerState(PlayerState.Crashed);
                return;
            }

            float launchTime = projectileController.GetUpliftLaunchTime();
            bool isLaunching = Time.time - projectile.GetLaunchTimestamp < launchTime;

            if (isLaunching)
            {
                playFlow.SetPlayerState(PlayerState.Launching);
                return;
            }

            if (groundRaycaster.IsGrounded)
            {
                playFlow.SetPlayerState(PlayerState.Surfing);
            }
            else
            {
                playFlow.SetPlayerState(PlayerState.Flying);
            }
        }
    }
}
