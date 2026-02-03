using System;
using _01_Scripts.Gameplay;
using BasicTools.InjectorMaster;
using GameSystems.LevelBoundingBox;
using Unity.VisualScripting;
using UnityEngine;
using FinishLine = _01_Scripts.Gameplay.FinishLine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Velocity clamp and reduction based,
    /// Glider - airtime will be basedon drop to the ground from speciffic height and wouldn't change velocity, so airtime would simply have drop rate reduced by the upgrade
    /// Board - drag rate or velocity reduction distance based, + factors like slope +- velocity and various surfaces water velocity reduction multiplier and sand velocity reduction multiplier
    /// Slingshot - gives the starting velocity which we reduce over time based on air time/ground time and start velocity... max upgrade wouldn't reduce velocity almost at all
    /// and all would depend from the player to "drive" it home... 
    /// </summary>
    public class ProjectileController : MonoBehaviour
    {
        
        [SerializeField] private SlingshotUpgrade slingShotUpgrade;
        [SerializeField] private BoardUpgrade boardUpgrade;
        [SerializeField] private GliderUpgrade glider;
        [SerializeField] private FinishLine finishLine;
        [SerializeField] private StartLine startLine;
        [SerializeField] private Transform startObject, finishObject;
        [SerializeField] private Projectile projectile;

        [SerializeField] private float launchPowerMultiplier,
            baseVelocitySpendRate,
            sandVelocitySpendRate,
            waterVelocitySpendRate,
            baseAirDropRate;
        private void OnEnable()
        {
            InjectorMaster.GetDependency<FinishLine>(InjectFinishLine);
        }
        private void InjectStartLine(StartLine obj)
        {
            startLine = obj;

            startObject.transform.position = startLine.transform.position.FlattenedXZ();
        }

        private void InjectFinishLine(FinishLine obj)
        {
            finishLine = obj;
            finishObject.transform.position = finishLine.transform.position.FlattenedXZ();
            InjectorMaster.GetDependency<StartLine>(InjectStartLine);
        }

        public float GetLaunchPower()
        {
            return slingShotUpgrade.CurrentLevel * launchPowerMultiplier;
        }
        
        

        /// <summary>
        /// Gets the downward force applied when airborne.
        /// Higher glider upgrade = less downward force (stays in air longer).
        /// </summary>
        public float GetAirborneDropForce()
        {
            
            float upgradeReduction = glider.CurrentLevel * 0.4f;
            return Mathf.Max(0.5f, baseAirDropRate - upgradeReduction);
        }

        /// <summary>
        /// Gets the base velocity spend rate for ground surfaces.
        /// Higher board upgrade = slower velocity spending (longer rides).
        /// </summary>
        public float GetBaseVelocitySpendRate()
        {
            float baseRate = 3f;
            float upgradeReduction = boardUpgrade.CurrentLevel * 0.4f;
            return Mathf.Max(0.5f, baseVelocitySpendRate - upgradeReduction);
        }

        /// <summary>
        /// Gets the water surface velocity spend multiplier.
        /// Water slows velocity spending compared to ground.
        /// Higher board upgrade = even slower spending in water.
        /// </summary>
        public float GetWaterSpendMultiplier()
        {
            
            float upgradeReduction = boardUpgrade.CurrentLevel * 0.05f;
            return Mathf.Max(0.3f, waterVelocitySpendRate - upgradeReduction);
        }

        /// <summary>
        /// Gets the sand surface velocity spend multiplier.
        /// Sand speeds up velocity spending compared to ground.
        /// Higher board upgrade = less punishing sand penalty.
        /// </summary>
        public float GetSandSpendMultiplier()
        {
            float upgradeReduction = boardUpgrade.CurrentLevel * 0.15f;
            return Mathf.Max(1.1f, sandVelocitySpendRate - upgradeReduction);
        }

        /// <summary>
        /// Gets the uphill slope penalty multiplier.
        /// Higher board upgrade = less penalty on uphill slopes.
        /// </summary>
        public float GetUphillSlopeMultiplier()
        {
            float upgradeReduction = boardUpgrade.CurrentLevel * 0.1f;
            return Mathf.Max(1.1f, baseVelocitySpendRate - upgradeReduction);
        }
    }
}
