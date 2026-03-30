using BasicCore.Helpers.TrackValue;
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
        [SerializeField] public AnimationCurve upgradesDistributionAccrosslevels;
        [SerializeField] public AnimationCurve glideToSpeedDistribution;
        [SerializeField] public AnimationCurve deathSlowdown;
        [SerializeField] public AnimationCurve upliftToAirDropCurveConnection;
        [SerializeField] public float deathSlowdownDuration;
        [Header("Slingshot - Launch Power, min = lvl. 0 max = lvl max")] [SerializeField]
        public Vector2 launchPowerBaseMinMax;

        [Header("Min value is at max level - least influence on initial speed, max value is at start")]


        [SerializeField] public Vector2 uplift_Normal_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_ForceMinMax;
        [SerializeField] public Vector2 airDropMinMax;
        [SerializeField] public Vector2 velocitySpendBaseMinMax;
        [SerializeField] public Vector2 waterSpendBaseMinMax;
        [SerializeField] public Vector2 sandSpendBaseMinMax;
        [SerializeField] public Vector2 uphillSpendBaseMinMax;
        [SerializeField] public Vector2 airSpendBaseMinMax;
        [SerializeField] public float jumpPadForceDuration;
        [SerializeField] public Vector2 jumpPadBoostAngle;
        [SerializeField] public float geyserForceDuration;
        [SerializeField] public Vector2 geyserBoostAngle;
        [SerializeField] public Vector2 speedPadBoostAngle;
        [SerializeField] public float speedPadForceDuration;

        [Header("Boosting current speed by this percentate ( 0 = 0%, 1 = 100%) of the current speed")]
        [SerializeField] [Range(0, 1)] public float velocityCapacityAdd;

        [SerializeField] public float minimumAirSpeed = 70;
        [SerializeField] public float glideDistanceCriteria;
        [SerializeField] public float airdropAccumulationSpeed = 1.5f;
        [TrackProperty][Header("DebugForTesting")] public bool EnableDebug = false;
        [TrackProperty][SerializeField][ShowIf("EnableDebug")] [Range(0, 65)] public float d_SlingShot, d_Glider, d_board;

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
                ("VelocitySpend (Board)", velocitySpendBaseMinMax, false),
                ("WaterSpend (Board)", waterSpendBaseMinMax, false),
                ("SandSpend (Board)", sandSpendBaseMinMax, false),
                ("UphillSpend (Board)", uphillSpendBaseMinMax, false),
                ("AirDrop (Glider)", airDropMinMax, false),
                ("AirSpend (Glider)", airSpendBaseMinMax, false),
                ("UpliftLaunchForce (Glider)", uplift_Launch_ForceMinMax, false),
                ("UpliftLaunchTime (Glider)", uplift_Launch_TimeMinMax, false),
                ("UpliftNormalTime (Glider)", uplift_Normal_TimeMinMax, false),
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
