using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems.LevelBoundingBox;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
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
        [SerializeField] private GameplaySettings gameSettings;

        [SerializeField] private VelocityHeightPredictor playrState;

        private void OnEnable()
        {
            InjectorMaster.GetDependency<FinishLine>(InjectFinishLine);
            InjectorMaster.CreateDependency(this);
        }

        /// <summary>
        /// Counter between 0-1
        /// </summary>
        /// <param name="counter"></param>
        /// <returns></returns>
        public float UpliftDropCurveEvaluation(float counter)
        {
            return gameSettings.projectileSettings.upliftToAirDropCurveConnection.Evaluate(Mathf.Clamp(counter, 0f, 1f));
        }
        public float GetVelocityBoostPercentage()
        {
            return gameSettings.projectileSettings.velocityCapacityAdd;
        }
        public Vector2 GetJumpPadForce()
        {
            return gameSettings.projectileSettings.jumpPadBoostAngle;
        }

        public float GetGeyserDuration()
        {
            return gameSettings.projectileSettings.geyserForceDuration;
        }
        public Vector2 GetGeyserForce()
        {
            return gameSettings.projectileSettings.geyserBoostAngle;
        }

        public float GetJumpPadDuration()
        {
            return gameSettings.projectileSettings.jumpPadForceDuration;
        }

        public Vector2 GetSpeedPadForce()
        {
            return gameSettings.projectileSettings.speedPadBoostAngle;
        }
        
        public float GetSpeedPadDuration()
        {
            return gameSettings.projectileSettings.speedPadForceDuration;
        }
        
        public Vector2 GetJumpPadBoostGain() => gameSettings.projectileSettings.jumpPadBoostGain;
        public Vector2 GetGeyserBoostGain() => gameSettings.projectileSettings.geyserBoostGain;
        public Vector2 GetSpeedPadBoostGain() => gameSettings.projectileSettings.speedPadBoostGain;
        public Vector2 GetBoosterUpgradeGain() => gameSettings.projectileSettings.boosterUpgradeGain;

        private float _bonusDistancePercent = 0f;
        public float BonusDistancePercent => _bonusDistancePercent;

        public void AddBoostDistanceGain(float percent)
        {
            _bonusDistancePercent += percent;
        }

        public float InAirNotFlyingDropForce()
        {
            int totalLevels = glider.GetMaxLevel();
            float currentLevel = glider.CurrentLevel;
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = gameSettings.projectileSettings.d_Glider;
            }

            
            return BTools.RemapValues(0, totalLevels,
                gameSettings.projectileSettings.inAirNOTFlyingMinMaxDropForce.x,
                gameSettings.projectileSettings.inAirNOTFlyingMinMaxDropForce.y, currentLevel);
        }
        private void InjectStartLine(StartLine obj)
        {
            
            //startObject.transform.position = startLine.transform.position.FlattenedXZ();
        }
        
        private void InjectFinishLine(FinishLine obj)
        {
            
            //finishObject.transform.position = finishLine.transform.position.FlattenedXZ();
            InjectorMaster.GetDependency<StartLine>(InjectStartLine);
        }

        public float GetMinAirSpeed()
        {
            return gameSettings.projectileSettings.minimumAirSpeed;
        }

        public float GetBaseTargetPercent(float pullRatio)
        {
            float slingshotLevel = slingShotUpgrade.GetTotalLevels();
            float boardLevel = boardUpgrade.GetTotalLevels();
            float gliderLevel = glider.GetTotalLevels();

            if (gameSettings.projectileSettings.EnableDebug)
            {
                slingshotLevel = gameSettings.projectileSettings.d_SlingShot;
                boardLevel = gameSettings.projectileSettings.d_board;
                gliderLevel = gameSettings.projectileSettings.d_Glider;
            }

            float avgLevel = (slingshotLevel + boardLevel + gliderLevel) / 3f;
            float maxLevel = (slingShotUpgrade.GetMaxLevel() + boardUpgrade.GetMaxLevel() + glider.GetMaxLevel()) / 3f;

            float avgRatio = maxLevel > 0 ? Mathf.Clamp01(avgLevel / maxLevel) : 0f;
            float curveEval = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(avgRatio);

            return Mathf.Lerp(
                gameSettings.projectileSettings.targetPercentMinMax.x,
                gameSettings.projectileSettings.targetPercentMinMax.y,
                curveEval) * pullRatio;
        }

        public float GetDistanceEnvelopeMultiplier(float distanceProgress, float pullRatio)
        {
            float baseTarget = GetBaseTargetPercent(pullRatio);
            float targetPercent = Mathf.Max(0f, baseTarget + _bonusDistancePercent);
            TrackValue.TrackDynamic("TargetDistance", targetPercent.ToString() + "%" );
            
            float proximityToLimit = Mathf.Clamp01(distanceProgress / Mathf.Max(0.001f, targetPercent));
            return gameSettings.projectileSettings.distanceDropCurve.Evaluate(proximityToLimit);
        }

        public float GetMaxHeight()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEval = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return Mathf.Lerp(
                gameSettings.projectileSettings.maxHeightMinMax.x,
                gameSettings.projectileSettings.maxHeightMinMax.y,
                curveEval);
        }

        public float GetGlideDistanceBudget()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEval = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return Mathf.Lerp(
                gameSettings.projectileSettings.glideDistanceBudgetMinMax.x,
                gameSettings.projectileSettings.glideDistanceBudgetMinMax.y,
                curveEval);
        }
        /// <summary>
        /// Gets the launch power based on slingshot upgrade level.
        /// Formula: Base + (Multiplier × Level)
        /// </summary>
        public float GetLaunchPower()
        {
            int max = slingShotUpgrade.GetMaxLevel();
            int currentLevel = slingShotUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_SlingShot;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            float speedDistributionCurve =
                gameSettings.projectileSettings.LaunchSpeedDistributionCurve.Evaluate(curveEvaluated);
            return BTools.RemapValues(0, 1, gameSettings.projectileSettings.launchPowerBaseMinMax.y, gameSettings.projectileSettings.launchPowerBaseMinMax.x, speedDistributionCurve);
        }

        public int GetLaunchPowerLevel() => slingShotUpgrade.GetTotalLevels();
        public float GetGlideFactor(float maxSpeed, float currentSpeed)
        {
            float remapped = BTools.RemapValues(maxSpeed, 0f, 0f, 1f, currentSpeed);
            float evaluated = gameSettings.projectileSettings.glideToSpeedDistribution.Evaluate(remapped);
            return evaluated;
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
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.airDropMinMax.x, gameSettings.projectileSettings.airDropMinMax.y, curveEvaluated);
            //return Mathf.Max(airDropMin, airDropBase - (glider.CurrentLevel * airDropMultiplier));
        }

        public float GetAirDropForceMax()
        {
            return gameSettings.projectileSettings.airDropMinMax.y;
        }
        public float GetSandPenalty()
        {
            int max = boardUpgrade.GetMaxLevel();
            int currentLevel = boardUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_board;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float sandpnlty = BTools.RemapValues(0, 1,
                gameSettings.projectileSettings.sandDistancePenaltyPerSecondMinMax.x,
                gameSettings.projectileSettings.sandDistancePenaltyPerSecondMinMax.y, remapped);
            return sandpnlty;
        }
        public float GetLaunchUplift()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.uplift_Launch_ForceMinMax.x, gameSettings.projectileSettings.uplift_Launch_ForceMinMax.y, curveEvaluated);
            // if (!isLaunching)
            // {
            //     return BTools.RemapValues(0f, 1f, uplift_Normal_ForceMinMax.x, uplift_Normal_ForceMinMax.y, curveEvaluated);
            // }
            // else
            // {
            //     
            // }
        }
        public float GetUpliftLaunchTime()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.uplift_Launch_TimeMinMax.x, gameSettings.projectileSettings.uplift_Launch_TimeMinMax.y, curveEvaluated);
        }
        public float GetUpliftTime(bool isLaunching = false)
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
            {
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            }
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            if (!isLaunching)
            {
                return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.uplift_Normal_TimeMinMax.x, gameSettings.projectileSettings.uplift_Normal_TimeMinMax.y, curveEvaluated);
            }
            else
            {
                return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.uplift_Launch_TimeMinMax.x, gameSettings.projectileSettings.uplift_Launch_TimeMinMax.y, curveEvaluated);
            }
        }
        // --- Velocity Spend Rate Methods (used by VelocitySpendStrategy) ---

        public float GetBaseVelocitySpendRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            int currentLevel = boardUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_board;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.velocitySpendBaseMinMax.x, gameSettings.projectileSettings.velocitySpendBaseMinMax.y, curveEvaluated);
        }

        public float GetWaterSpendRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            int currentLevel = boardUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_board;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.waterSpendBaseMinMax.x, gameSettings.projectileSettings.waterSpendBaseMinMax.y, curveEvaluated);
        }

        public float GetSandSpendRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            int currentLevel = boardUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_board;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.sandSpendBaseMinMax.x, gameSettings.projectileSettings.sandSpendBaseMinMax.y, curveEvaluated);
        }

        public float GetUphillSlopeRate()
        {
            int max = boardUpgrade.GetMaxLevel();
            int currentLevel = boardUpgrade.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_board;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.uphillSpendBaseMinMax.x, gameSettings.projectileSettings.uphillSpendBaseMinMax.y, curveEvaluated);
        }

        public float GetAirSpend()
        {
            int max = glider.GetMaxLevel();
            int currentLevel = glider.GetTotalLevels();
            if (gameSettings.projectileSettings.EnableDebug)
                currentLevel = (int)gameSettings.projectileSettings.d_Glider;
            float remapped = BTools.RemapValues(0f, max, 0f, 1f, currentLevel);
            float curveEvaluated = gameSettings.projectileSettings.upgradesDistributionAccrosslevels.Evaluate(remapped);
            return BTools.RemapValues(0f, 1f, gameSettings.projectileSettings.airSpendBaseMinMax.x, gameSettings.projectileSettings.airSpendBaseMinMax.y, curveEvaluated);
        }

        public float GetDeathVelocityDuration()
        {
            return gameSettings.projectileSettings.deathSlowdownDuration;
        }
        public float DeathVelocityDropEvaluate(float counter)
        {
            return gameSettings.projectileSettings.deathSlowdown.Evaluate(BTools.RemapValues(gameSettings.projectileSettings.deathSlowdownDuration, 0f, 0f, 1f, counter));
        }

        public float GetAirDropAccumulationSpeed()
        {
            return gameSettings.projectileSettings.airdropAccumulationSpeed;
        }
    }
   
}
