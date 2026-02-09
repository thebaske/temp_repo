using System;
using _01_Scripts.Gameplay;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems.LevelBoundingBox;
using Unity.VisualScripting;
using UnityEngine;
using FinishLine = _01_Scripts.Gameplay.FinishLine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Upgrade system using formula: BaseValue + (Multiplier × Level)
    /// For reduction effects: BaseValue - (Multiplier × Level) clamped to MinValue
    /// All values configurable in Inspector for balancing
    /// </summary>
    public class ProjectileController : MonoBehaviour
    {
        [Header("Upgrade Dependencies")]
        [SerializeField] private SlingshotUpgrade slingShotUpgrade;
        [SerializeField] private BoardUpgrade boardUpgrade;
        [SerializeField] private GliderUpgrade glider;
        [SerializeField] private FinishLine finishLine;
        [SerializeField] private StartLine startLine;
        [SerializeField] private Transform startObject, finishObject;
        [SerializeField] private Projectile projectile;

        [Header("Slingshot - Launch Power")]
        [Tooltip("Base launch power at level 0")]
        [SerializeField] private float launchPowerBase = 1f;
        [Tooltip("Power added per upgrade level")]
        [SerializeField] private float launchPowerMultiplier = 2f;

        [Header("Glider - Air Drop Rate (Lower = Better)")]
        [Tooltip("Base downward force at level 0")]
        [SerializeField] private float airDropBase = 2f;
        [Tooltip("Drop rate reduction per level (subtracted)")]
        [SerializeField] private float airDropMultiplier = 0.4f;
        [Tooltip("Minimum drop rate (cannot go below this)")]
        [SerializeField] private float airDropMin = 0.5f;

        [Header("Board - Velocity Spend Rate (Lower = Better)")]
        [Tooltip("Base velocity spend on ground at level 0")]
        [SerializeField] private float velocitySpendBase = 3f;
        [Tooltip("Spend rate reduction per level (subtracted)")]
        [SerializeField] private float velocitySpendMultiplier = 0.4f;
        [Tooltip("Minimum spend rate")]
        [SerializeField] private float velocitySpendMin = 0.5f;

        [Header("Board - Water Multiplier (Lower = Better)")]
        [Tooltip("Base water velocity multiplier at level 0")]
        [SerializeField] private float waterSpendBase = 0.8f;
        [Tooltip("Multiplier reduction per level (subtracted)")]
        [SerializeField] private float waterSpendMultiplier = 0.05f;
        [Tooltip("Minimum water multiplier")]
        [SerializeField] private float waterSpendMin = 0.3f;

        [Header("Board - Sand Multiplier (Lower = Better)")]
        [Tooltip("Base sand velocity multiplier at level 0")]
        [SerializeField] private float sandSpendBase = 2.5f;
        [Tooltip("Multiplier reduction per level (subtracted)")]
        [SerializeField] private float sandSpendMultiplier = 0.15f;
        [Tooltip("Minimum sand multiplier")]
        [SerializeField] private float sandSpendMin = 1.1f;

        [Header("Board - Uphill Slope (Lower = Better)")]
        [Tooltip("Base uphill penalty multiplier at level 0")]
        [SerializeField] private float uphillSpendBase = 2f;
        [Tooltip("Penalty reduction per level (subtracted)")]
        [SerializeField] private float uphillSpendMultiplier = 0.1f;
        [Tooltip("Minimum uphill penalty")]
        [SerializeField] private float uphillSpendMin = 1.1f;

        private void OnEnable()
        {
            InjectorMaster.GetDependency<FinishLine>(InjectFinishLine);
            InjectorMaster.CreateDependency(this);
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

        /// <summary>
        /// Gets the launch power based on slingshot upgrade level.
        /// Formula: Base + (Multiplier × Level)
        /// </summary>
        public float GetLaunchPower()
        {
            return launchPowerBase + (slingShotUpgrade.CurrentLevel * launchPowerMultiplier);
        }

        /// <summary>
        /// Gets the downward force applied when airborne.
        /// Higher glider upgrade = less downward force (stays in air longer).
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetAirborneDropForce()
        {
            int max = glider.GetMaxLevel();
            return BTools.RemapValues(0, max, airDropBase, airDropMin, max);
            //return Mathf.Max(airDropMin, airDropBase - (glider.CurrentLevel * airDropMultiplier));
        }

        /// <summary>
        /// Gets the base velocity spend rate for ground surfaces.
        /// Higher board upgrade = slower velocity spending (longer rides).
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetBaseVelocitySpendRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            return BTools.RemapValues(0, max, velocitySpendBase, velocitySpendMin, max);
            //return Mathf.Max(velocitySpendMin, velocitySpendBase - (boardUpgrade.CurrentLevel * velocitySpendMultiplier));
        }

        /// <summary>
        /// Gets the water surface velocity spend multiplier.
        /// Water slows velocity spending compared to ground.
        /// Higher board upgrade = even slower spending in water.
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetWaterSpendRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            return BTools.RemapValues(0, max, waterSpendBase, waterSpendMin, max);
            //return Mathf.Max(waterSpendMin, waterSpendBase - (boardUpgrade.CurrentLevel * waterSpendMultiplier));
        }

        /// <summary>
        /// Gets the sand surface velocity spend multiplier.
        /// Sand speeds up velocity spending compared to ground.
        /// Higher board upgrade = less punishing sand penalty.
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetSandSpendRate()
        {
            
            int max = boardUpgrade.GetMaxLevel();
            return BTools.RemapValues(0, max, sandSpendBase, sandSpendMin, max);
            //return Mathf.Max(sandSpendMin, sandSpendBase - (boardUpgrade.CurrentLevel * sandSpendMultiplier));
        }

        /// <summary>
        /// Gets the uphill slope penalty multiplier.
        /// Higher board upgrade = less penalty on uphill slopes.
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetUphillSlopeRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            return BTools.RemapValues(0, max, uphillSpendBase, uphillSpendMin, max);
            //return Mathf.Max(uphillSpendMin, uphillSpendBase - (boardUpgrade.CurrentLevel * uphillSpendMultiplier));
        }
    }
}
