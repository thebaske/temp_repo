using System;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using System.IO;
using System.Text;
#endif

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [System.Serializable]
    public class ProjectileSettings
    {
        [HideInInspector, NonSerialized]
        public VelocityMechanicType ActiveMechanic = VelocityMechanicType.DistanceEnvelope;

        [SerializeField] public AnimationCurve upgradesDistributionAccrosslevels;
        [SerializeField] public AnimationCurve glideToSpeedDistribution;
        [SerializeField] public AnimationCurve deathSlowdown;
        [SerializeField] public AnimationCurve upliftToAirDropCurveConnection;
        [SerializeField] public float deathSlowdownDuration;
        [Header("Slingshot - Launch Power, min = lvl. 0 max = lvl max")] [SerializeField]
        public Vector2 launchPowerBaseMinMax;

        public AnimationCurve LaunchSpeedDistributionCurve;
        [Header("Min value is at max level - least influence on initial speed, max value is at start")]


        [SerializeField] public Vector2 uplift_Normal_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_ForceMinMax;
        [SerializeField] public Vector2 airDropMinMax;
        [SerializeField] public float jumpPadForceDuration;
        [SerializeField] public Vector2 jumpPadBoostAngle;
        [SerializeField] public float geyserForceDuration;
        [SerializeField] public Vector2 geyserBoostAngle;
        [SerializeField] public Vector2 speedPadBoostAngle;
        [SerializeField] public float speedPadForceDuration;

        [Header("Booster Distance Gains (x = speed recovery 0-1, y = distance gain 0-1)")]
        [SerializeField] public Vector2 jumpPadBoostGain;
        [SerializeField] public Vector2 geyserBoostGain;
        [SerializeField] public Vector2 speedPadBoostGain;
        [SerializeField] public Vector2 boosterUpgradeGain;

        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [Header("Velocity Spend Rates (VelocitySpend mechanic only)")]
        [SerializeField] public Vector2 velocitySpendBaseMinMax;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [SerializeField] public Vector2 waterSpendBaseMinMax;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [SerializeField] public Vector2 sandSpendBaseMinMax;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [SerializeField] public Vector2 uphillSpendBaseMinMax;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [SerializeField] public Vector2 airSpendBaseMinMax;

        [Header("Boosting current speed by this percentate ( 0 = 0%, 1 = 100%) of the current speed")]
        [SerializeField] [Range(0, 1)] public float velocityCapacityAdd;

        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [Header("Distance Envelope")]
        [SerializeField] public AnimationCurve distanceDropCurve;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [SerializeField] public Vector2 targetPercentMinMax = new Vector2(0.15f, 1.0f);
        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [SerializeField] public float groundEnvelopeLerpSpeed = 30f;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [SerializeField] public float airEnvelopeLerpSpeed = 10f;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [Tooltip("Distance % lost per sand entry. One-shot on first contact, re-arms when player leaves sand. (0.1 = 10% per entry)")]
        [SerializeField] public Vector2 sandDistancePenaltyPerSecondMinMax;

        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [Tooltip("Top of the death-zone danger band, expressed as a multiplier of the death threshold. While capacity sits below dangerBandTop = deathThreshold × this, continuous drain pulls capacity down toward death. Closes the gap where _envelopeTarget lands just above deathThreshold and MoveTowards becomes idempotent. 1.5 = band spans [deathThreshold .. 1.5 × deathThreshold].")]
        [SerializeField] public float deathZoneDangerBandMultiplier = 1.5f;
        [ShowIf("@ActiveMechanic == VelocityMechanicType.DistanceEnvelope")]
        [Tooltip("Linear drain coefficient inside the danger band. Drain per second = (dangerBandTop − capacity) × this. At coeff ≈ 3, drain near deathThreshold matches the legacy 16 u/s flat drain and grows further below. Higher = sharper commit-to-die at low speeds.")]
        [SerializeField] public float deathZoneDangerDrainCoeff = 3.0f;

        [Header("Glider Height Cap")]
        [SerializeField] public Vector2 maxHeightMinMax = new Vector2(15f, 80f);
        [SerializeField] [Range(0f, 1f)] public float heightFadeStartPercent = 0.6f;

        [Header("Glider Distance Budget")]
        [Tooltip("Per-flight horizontal distance budget, scaled by glider upgrade level (x = no upgrade, y = max upgrade). Resets on every ground→air transition (launch / jump pad / cliff).")]
        [SerializeField] public Vector2 glideDistanceBudgetMinMax = new Vector2(50f, 200f);

        [Header("Dynamic Ceiling")]
        [Tooltip("Velocity-capacity ratio (capacity / launchSpeed) at which the ceiling collapses to 0. 0.10 = ceiling = 0 once capacity drops to 10% of launch speed.")]
        [Range(0.0f, 0.5f)]
        [SerializeField] public float ceilingSpeedFloorPercent = 0.10f;

        [Tooltip("Per-flight distance progress (flown / budget) at which the distance press starts pulling the ceiling down. 0.60 = no distance pressure below 60% of budget; ceiling reaches 0 at 100%.")]
        [Range(0.0f, 1.0f)]
        [SerializeField] public float ceilingDistancePressStartPercent = 0.60f;

        [Tooltip("Maximum downward acceleration applied when the player is above the dynamic ceiling. Scales linearly with overshoot up to aboveCeilingPressFullOvershoot meters.")]
        [SerializeField] public float aboveCeilingDownwardPress = 30f;

        [Tooltip("Overshoot distance (meters above ceiling) at which the downward press reaches its maximum value.")]
        [SerializeField] public float aboveCeilingPressFullOvershoot = 5f;

        [Tooltip("Per-second ramp rate for the downward press when flight distance is exhausted. Force is multiplied by a 0→1 ramp that grows at this rate, so the onset is gradual instead of instant. 1.0 = reaches full force in 1 second, 0.5 = 2 seconds, 2.0 = 0.5 seconds. Lower = smoother, longer transition.")]
        [SerializeField] public float exhaustionForceRampSpeed = 1f;

        [SerializeField] public float minimumAirSpeed = 70;
        [SerializeField] public float airdropAccumulationSpeed = 1.5f;
        [SerializeField] public Vector2 inAirNOTFlyingMinMaxDropForce;
        [TrackProperty][Header("DebugForTesting")] public bool EnableDebug = false;
        [TrackProperty][SerializeField][ShowIf("EnableDebug")] [Range(0, 65)] public float d_SlingShot, d_Glider, d_board;

        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Slingshot only")][FoldoutGroup("Projected Theoretical Max")]
        private string DebugProjectedSlingshot => EnableDebug ? $"{ComputeTargetPercent(d_SlingShot, 0, 0):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Board only")][FoldoutGroup("Projected Theoretical Max")]
        private string DebugProjectedBoard => EnableDebug ? $"{ComputeTargetPercent(0, 0, d_board):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Glider only")][FoldoutGroup("Projected Theoretical Max")]
        private string DebugProjectedGlider => EnableDebug ? $"{ComputeTargetPercent(0, d_Glider, 0):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Combined")][GUIColor(0.4f, 1f, 0.4f)][FoldoutGroup("Projected Theoretical Max")]
        private string DebugProjectedCombined => EnableDebug ? $"{ComputeTargetPercent(d_SlingShot, d_Glider, d_board):F1}%" : "";

        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Slingshot only")][FoldoutGroup("Estimated Stopping Point")]
        private string DebugEstimatedSlingshot => EnableDebug ? $"{ComputeEstimatedStop(d_SlingShot, 0, 0):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Board only")][FoldoutGroup("Estimated Stopping Point")]
        private string DebugEstimatedBoard => EnableDebug ? $"{ComputeEstimatedStop(0, 0, d_board):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Glider only")][FoldoutGroup("Estimated Stopping Point")]
        private string DebugEstimatedGlider => EnableDebug ? $"{ComputeEstimatedStop(0, d_Glider, 0):F1}%" : "";
        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Combined")][GUIColor(1f, 0.9f, 0.3f)][FoldoutGroup("Estimated Stopping Point")]
        private string DebugEstimatedCombined => EnableDebug ? $"{ComputeEstimatedStop(d_SlingShot, d_Glider, d_board):F1}%" : "";

        [ShowInInspector][ShowIf("EnableDebug")][LabelText("Max Height")][FoldoutGroup("Glider Height Cap")]
        private string DebugMaxHeight => EnableDebug ? $"{ComputeMaxHeight(d_Glider):F1}m" : "";

        private float ComputeMaxHeight(float gliderLevel)
        {
            if (upgradesDistributionAccrosslevels == null) return 0f;
            float ratio = Mathf.Clamp01(gliderLevel / 65f);
            float curveEval = upgradesDistributionAccrosslevels.Evaluate(ratio);
            return Mathf.Lerp(maxHeightMinMax.x, maxHeightMinMax.y, curveEval);
        }

        private float ComputeTargetPercent(float sling, float glider, float board)
            => ComputeTargetPercent(upgradesDistributionAccrosslevels, targetPercentMinMax, sling, glider, board);

        private float ComputeEstimatedStop(float sling, float glider, float board)
            => ComputeEstimatedStop(upgradesDistributionAccrosslevels, distanceDropCurve, targetPercentMinMax, sling, glider, board);

        public static float ComputeTargetPercent(
            AnimationCurve upgradesDist,
            Vector2 targetPctMinMax,
            float sling,
            float glider,
            float board,
            float maxPerTrack = 65f)
        {
            if (upgradesDist == null) return 0f;
            float avgRatio = Mathf.Clamp01(((sling + glider + board) / 3f) / maxPerTrack);
            float curveEval = upgradesDist.Evaluate(avgRatio);
            return Mathf.Lerp(targetPctMinMax.x, targetPctMinMax.y, curveEval) * 100f;
        }

        
        public static float ComputeEstimatedStop(
            AnimationCurve upgradesDist,
            AnimationCurve distanceDrop,
            Vector2 targetPctMinMax,
            float sling,
            float glider,
            float board,
            float maxPerTrack = 65f)
        {
            if (upgradesDist == null || distanceDrop == null) return 0f;
            float targetPct = ComputeTargetPercent(upgradesDist, targetPctMinMax, sling, glider, board, maxPerTrack) / 100f;
            if (targetPct < 0.001f) return 0f;

            float avgRatio = Mathf.Clamp01(((sling + glider + board) / 3f) / maxPerTrack);
            float curveEval = upgradesDist.Evaluate(avgRatio);
            float normalizedSpendRate = Mathf.Lerp(0.15f, 0.04f, curveEval);

            float speed = 1f;
            const int steps = 200;
            for (int i = 0; i < steps; i++)
            {
                float distanceProgress = (i / (float)steps) * targetPct;
                float proximity = Mathf.Clamp01(distanceProgress / targetPct);
                float envelope = distanceDrop.Evaluate(proximity);

                if (speed > envelope) speed = envelope;
                speed -= normalizedSpendRate / steps;

                if (speed <= 0.05f)
                    return distanceProgress * 100f;
            }
            return targetPct * 100f;
        }

#if UNITY_EDITOR
        private const int ExportMaxLevel = 65;

        [Button("Export Upgrade Progression to CSV"), PropertyOrder(100)]
        public void ExportUpgradeProgression()
        {
            if (upgradesDistributionAccrosslevels == null)
            {
                Debug.LogError("upgradesDistributionAccrosslevels curve is not assigned.");
                return;
            }

            var props = new[]
            {
                ("LaunchPower (Sling)", launchPowerBaseMinMax, true),
                ("AirDrop (Glider)", airDropMinMax, false),
                ("UpliftLaunchForce (Glider)", uplift_Launch_ForceMinMax, false),
                ("UpliftLaunchTime (Glider)", uplift_Launch_TimeMinMax, false),
                ("UpliftNormalTime (Glider)", uplift_Normal_TimeMinMax, false),
                ("MaxHeight (Glider)", maxHeightMinMax, false),
                ("TargetPercent (Envelope)", targetPercentMinMax, false),
            };

            StringBuilder csv = new StringBuilder();

            // Header row
            csv.Append("Level");
            foreach (var (name, _, _) in props)
            {
                csv.Append($",{name} Value,{name} %Change");
            }
            csv.AppendLine();

            // Compute values per level and % change
            float[] prevValues = new float[props.Length];

            for (int level = 0; level <= ExportMaxLevel; level++)
            {
                float t = Mathf.Clamp01(level / (float)ExportMaxLevel);
                float curveValue = upgradesDistributionAccrosslevels.Evaluate(t);

                csv.Append(level);

                for (int p = 0; p < props.Length; p++)
                {
                    var (_, minMax, reversed) = props[p];
                    float value = reversed
                        ? Mathf.Lerp(minMax.y, minMax.x, curveValue)
                        : Mathf.Lerp(minMax.x, minMax.y, curveValue);

                    string pctChange = "";
                    if (level > 0 && Mathf.Abs(prevValues[p]) > 0.0001f)
                    {
                        float pct = (value - prevValues[p]) / Mathf.Abs(prevValues[p]) * 100f;
                        pctChange = pct.ToString("F2") + "%";
                    }

                    csv.Append($",{value:F4},{pctChange}");
                    prevValues[p] = value;
                }

                csv.AppendLine();
            }

            string result = csv.ToString();

            // Copy to clipboard
            GUIUtility.systemCopyBuffer = result;
            Debug.Log("Upgrade progression copied to clipboard!");

            // Also save to file
            string path = Path.Combine(Application.dataPath, "UpgradeProgressionExport.csv");
            File.WriteAllText(path, result);
            Debug.Log("CSV exported to: " + path);
            UnityEditor.EditorUtility.RevealInFinder(path);
        }
#endif
    }
}
