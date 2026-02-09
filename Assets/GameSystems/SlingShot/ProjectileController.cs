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

        [Header("Slingshot - Launch Power, min = lvl. 0 max = lvl max")] [SerializeField]
        private MinMaxValues launchPowerBase;
        [Header("Min value is at max level - least influence on initial speed, max value is at start")] 
        
        [SerializeField]
        private MinMaxValues airDrop;
        [SerializeField]private MinMaxValues velocitySpendBase;
        [SerializeField]private MinMaxValues waterSpendBase;
        [SerializeField]private MinMaxValues sandSpendBase;
        [SerializeField]private MinMaxValues uphillSpendBase;
      
      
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
            int max = slingShotUpgrade.GetMaxLevel();
            int currentLevel = slingShotUpgrade.GetTotalLevels();
            return BTools.RemapValues(0, max, launchPowerBase.MinValue, launchPowerBase.MaxValue, currentLevel);
        }

        /// <summary>
        /// Gets the downward force applied when airborne.
        /// Higher glider upgrade = less downward force (stays in air longer).
        /// Formula: Base - (Multiplier × Level), clamped to Min
        /// </summary>
        public float GetAirborneDropForce()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            return BTools.RemapValues(0, max, airDrop.MaxValue, airDrop.MinValue, currentLevel);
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
            int currentLevel = boardUpgrade.GetTotalLevels();
            return BTools.RemapValues(0, max, velocitySpendBase.MaxValue, velocitySpendBase.MinValue, currentLevel);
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
            int currentLevel = boardUpgrade.GetTotalLevels();
            return BTools.RemapValues(0, max, waterSpendBase.MaxValue, waterSpendBase.MinValue, currentLevel);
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
            int currentLevel = boardUpgrade.GetTotalLevels();
            return BTools.RemapValues(0, max, sandSpendBase.MaxValue, sandSpendBase.MinValue, currentLevel);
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
            int currentLevel = boardUpgrade.GetTotalLevels();
            return BTools.RemapValues(0, max, uphillSpendBase.MaxValue, uphillSpendBase.MinValue, currentLevel);
            //return Mathf.Max(uphillSpendMin, uphillSpendBase - (boardUpgrade.CurrentLevel * uphillSpendMultiplier));
        }

        [System.Serializable]
        public struct MinMaxValues
        {
            public AnimationCurve valuePropagation;
            public float MaxValue;
            public float MinValue;

            public float GetPropagationValue(int level, int levelMax)
            {
                float remapped = BTools.RemapValues(0, levelMax, 0f, 1f, level);
                float propagation = valuePropagation.Evaluate(remapped);
                return BTools.RemapValues(0f, 1f, MaxValue, MinValue, propagation);

            }
        }
    }
}
