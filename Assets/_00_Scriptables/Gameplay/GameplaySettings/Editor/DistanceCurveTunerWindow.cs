#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using GameSettingsAsset = _00_Scriptables.Gameplay.GameplaySettings.GameplaySettings;
using ProjectileSettings = _00_Scriptables.Gameplay.GameplaySettings.ProjectileSettings;

namespace _00_Scriptables.Gameplay.GameplaySettings.Editor
{
    public class DistanceCurveTunerWindow : EditorWindow
    {
        private const float MaxPerTrack = 65f;
        private const int TotalUpgradesMax = 195;
        private const int CurveSampleCount = 128;

        [SerializeField] private GameSettingsAsset gameplaySettings;
        [SerializeField] private float scrubberT = 0.5f;
        [SerializeField] private float distanceMetresAt100Percent = 200f;
        [SerializeField] private bool autoBuyIncomeUpgrades = false;

        private SerializedObject _so;
        private SerializedProperty _curveProp;
        private bool _draggingScrubber;

        private UpgradeEconomySimulator.SimResult _sim;
        private bool _simDirty = true;

        [MenuItem("Tools/Slingshot/Distance Curve Tuner")]
        public static void ShowWindow()
        {
            var w = GetWindow<DistanceCurveTunerWindow>("Distance Curve Tuner");
            w.minSize = new Vector2(640, 540);
            w.Show();
        }

        private void OnGUI()
        {
            DrawHeader();
            if (gameplaySettings == null) return;

            EnsureSerializedObject();
            if (_curveProp == null)
            {
                EditorGUILayout.HelpBox(
                    "Could not locate projectileSettings.upgradesDistributionAccrosslevels on the selected asset.",
                    MessageType.Error);
                return;
            }

            DrawCurveEditRow();
            DrawEconomyPanel();
            RecomputeSimIfDirty();
            DrawSimWarnings();
            DrawCanvas();
        }

        private void EnsureSerializedObject()
        {
            if (gameplaySettings == null)
            {
                _so = null;
                _curveProp = null;
                return;
            }
            if (_so == null || _so.targetObject != gameplaySettings)
            {
                _so = new SerializedObject(gameplaySettings);
                var projectileProp = _so.FindProperty("projectileSettings");
                _curveProp = projectileProp?.FindPropertyRelative("upgradesDistributionAccrosslevels");
                _simDirty = true;
            }
        }

        private void DrawHeader()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            var newAsset = (GameSettingsAsset)EditorGUILayout.ObjectField(
                "GameplaySettings", gameplaySettings, typeof(GameSettingsAsset), false);
            if (newAsset != gameplaySettings)
            {
                gameplaySettings = newAsset;
                _so = null;
                _curveProp = null;
                _simDirty = true;
            }

            if (gameplaySettings == null)
            {
                EditorGUILayout.HelpBox("Assign a GameplaySettings asset to begin.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();
        }

        private void DrawCurveEditRow()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            _so.Update();
            EditorGUILayout.PropertyField(_curveProp, new GUIContent("Upgrades Distribution Curve"));
            if (_so.ApplyModifiedProperties())
            {
                Repaint();
                _simDirty = true;
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Reset to Linear Default", GUILayout.Width(200)))
            {
                if (EditorUtility.DisplayDialog(
                    "Reset Curve?",
                    "Reset upgradesDistributionAccrosslevels to linear (0,0) → (1,1)?",
                    "Reset", "Cancel"))
                {
                    _so.Update();
                    _curveProp.animationCurveValue = AnimationCurve.Linear(0f, 0f, 1f, 1f);
                    _so.ApplyModifiedProperties();
                    Repaint();
                    _simDirty = true;
                }
            }
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        private void DrawEconomyPanel()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Economy Simulation (distance income only)", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            distanceMetresAt100Percent = EditorGUILayout.FloatField(
                new GUIContent("Level Distance @ 100% (m)",
                    "World metres travelled when ComputeEstimatedStop returns 100%. " +
                    "At runtime this equals (level finish-line distance from start) × 0.2 (DistanceTracker.distanceMultiplier). " +
                    "Tune per-level to see how the tries-curve shifts."),
                distanceMetresAt100Percent);
            autoBuyIncomeUpgrades = EditorGUILayout.Toggle(
                new GUIContent("Auto-buy income upgrades",
                    "Off (default): income multiplier stays at multiplierDefault — pessimistic minimum. " +
                    "On: simulator competes income upgrades against the 195 distance ones using the same even-spread rule. " +
                    "Income purchases are extra tries spent off the U/195 axis."),
                autoBuyIncomeUpgrades);
            if (EditorGUI.EndChangeCheck()) _simDirty = true;

            if (gameplaySettings != null)
            {
                var rs = gameplaySettings.rewardSettings;
                var ms = gameplaySettings.multiplierUpgradeSettings;
                string slingBp = gameplaySettings.slingshotUpgradeSettings != null ? gameplaySettings.slingshotUpgradeSettings.basePrice.ToString() : "—";
                string gliderBp = gameplaySettings.gliderUpgradeSettings != null ? gameplaySettings.gliderUpgradeSettings.basePrice.ToString() : "—";
                string boardBp = gameplaySettings.boardUpgradeSettings != null ? gameplaySettings.boardUpgradeSettings.basePrice.ToString() : "—";
                EditorGUILayout.LabelField(
                    $"rewardPerMeter: {(rs != null ? rs.rewardPerMeter.ToString("F3") : "—")}    " +
                    $"multiplierDefault: {(ms != null ? ms.multiplierDefault.ToString("F2") : "—")}    " +
                    $"basePrice (sling / glider / board): {slingBp} / {gliderBp} / {boardBp}",
                    EditorStyles.miniLabel);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Recompute", GUILayout.Width(120))) _simDirty = true;
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        private void RecomputeSimIfDirty()
        {
            if (!_simDirty || gameplaySettings == null) return;
            var cfg = new UpgradeEconomySimulator.SimConfig
            {
                distanceMetresAt100Percent = Mathf.Max(0.01f, distanceMetresAt100Percent),
                autoBuyIncomeUpgrades = autoBuyIncomeUpgrades,
                safetyTriesCap = 100_000,
            };
            _sim = UpgradeEconomySimulator.Simulate(gameplaySettings, cfg);
            _simDirty = false;
        }

        private void DrawSimWarnings()
        {
            if (!_sim.valid || _sim.firstUnreachableUpgradeIndex < 0) return;
            string msg = _sim.gemLockedUpgrades > 0
                ? $"{_sim.gemLockedUpgrades} upgrade(s) on a Gem-priced track can't be funded by distance income. " +
                  $"First unreachable upgrade index: {_sim.firstUnreachableUpgradeIndex}."
                : $"Pricing exceeds earnings before all upgrades — first unreachable at upgrade {_sim.firstUnreachableUpgradeIndex} (safety cap = 100,000 tries).";
            EditorGUILayout.HelpBox(msg, MessageType.Warning);
        }

        private void DrawCanvas()
        {
            var projectile = gameplaySettings.projectileSettings;
            if (projectile.upgradesDistributionAccrosslevels == null || projectile.distanceDropCurve == null)
            {
                EditorGUILayout.HelpBox(
                    "ProjectileSettings requires both upgradesDistributionAccrosslevels and distanceDropCurve to be assigned.",
                    MessageType.Warning);
                return;
            }

            GUILayout.Space(18);
            GUILayout.Label("Top labels: Level % reached (computed live from curves + targetPercentMinMax)",
                EditorStyles.miniBoldLabel);

            Rect outer = EditorGUILayout.GetControlRect(false, 356f);

            const float leftPad = 52f;
            const float rightPad = 20f;
            const float topPad = 26f;
            const float bottomPad = 64f;

            Rect canvas = new Rect(
                outer.x + leftPad,
                outer.y + topPad,
                outer.width - leftPad - rightPad,
                outer.height - topPad - bottomPad);

            EditorGUI.DrawRect(canvas, new Color(0.15f, 0.15f, 0.18f));
            DrawGridLines(canvas);
            DrawAxisLabels(canvas, projectile);
            DrawCurve(canvas, projectile.upgradesDistributionAccrosslevels);
            DrawScrubber(canvas);
            HandleScrubberInput(canvas);

            DrawReadout(projectile, outer);
        }

        private void DrawGridLines(Rect canvas)
        {
            Color gridMinor = new Color(1f, 1f, 1f, 0.06f);
            Color gridMajor = new Color(1f, 1f, 1f, 0.15f);
            for (int i = 0; i <= 4; i++)
            {
                float x = canvas.x + canvas.width * (i / 4f);
                Color c = (i == 0 || i == 4) ? gridMajor : gridMinor;
                EditorGUI.DrawRect(new Rect(x, canvas.y, 1f, canvas.height), c);
            }
            for (int i = 0; i <= 4; i++)
            {
                float y = canvas.y + canvas.height * (i / 4f);
                Color c = (i == 0 || i == 4) ? gridMajor : gridMinor;
                EditorGUI.DrawRect(new Rect(canvas.x, y, canvas.width, 1f), c);
            }
        }

        private void DrawAxisLabels(Rect canvas, ProjectileSettings projectile)
        {
            var center = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            var right = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };

            int[] upgradeTicks = { 0, 48, 97, 146, 195 };
            var triesStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.75f, 0.3f) },
            };
            for (int i = 0; i <= 4; i++)
            {
                float x = canvas.x + canvas.width * (i / 4f);
                GUI.Label(new Rect(x - 30f, canvas.yMax + 4f, 60f, 14f), upgradeTicks[i].ToString(), center);

                string triesLabel = TriesLabelAt(upgradeTicks[i]);
                GUI.Label(new Rect(x - 40f, canvas.yMax + 20f, 80f, 14f), triesLabel, triesStyle);
            }
            GUI.Label(
                new Rect(canvas.x, canvas.yMax + 38f, canvas.width, 14f),
                "Upgrade count (0 → 195) — orange row = simulated tries to afford",
                new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.UpperCenter,
                    fontStyle = FontStyle.Italic
                });

            for (int i = 0; i <= 4; i++)
            {
                float t = i / 4f;
                float avgLevel = t * MaxPerTrack;
                float levelPct = ProjectileSettings.ComputeEstimatedStop(
                    projectile.upgradesDistributionAccrosslevels,
                    projectile.distanceDropCurve,
                    projectile.targetPercentMinMax,
                    avgLevel, avgLevel, avgLevel,
                    MaxPerTrack);
                float x = canvas.x + canvas.width * t;
                GUI.Label(new Rect(x - 30f, canvas.y - 18f, 60f, 14f), $"{levelPct:F0}%", center);
            }

            for (int i = 0; i <= 4; i++)
            {
                float y = canvas.y + canvas.height * (1f - i / 4f);
                GUI.Label(new Rect(canvas.x - 44f, y - 7f, 38f, 14f), (i / 4f).ToString("F2"), right);
            }
        }

        private void DrawCurve(Rect canvas, AnimationCurve curve)
        {
            Handles.color = new Color(0.35f, 0.9f, 1f, 1f);
            Vector3[] points = new Vector3[CurveSampleCount];
            for (int i = 0; i < CurveSampleCount; i++)
            {
                float t = i / (float)(CurveSampleCount - 1);
                float y = Mathf.Clamp01(curve.Evaluate(t));
                points[i] = new Vector3(
                    canvas.x + canvas.width * t,
                    canvas.y + canvas.height * (1f - y),
                    0f);
            }
            Handles.DrawAAPolyLine(2.5f, points);
        }

        private void DrawScrubber(Rect canvas)
        {
            float x = canvas.x + canvas.width * scrubberT;
            EditorGUI.DrawRect(
                new Rect(x - 1f, canvas.y, 2f, canvas.height),
                new Color(1f, 0.6f, 0.2f, 0.95f));

            int upgrades = Mathf.RoundToInt(scrubberT * TotalUpgradesMax);
            var labelStyle = new GUIStyle(EditorStyles.miniBoldLabel)
            {
                normal = { textColor = new Color(1f, 0.75f, 0.3f) }
            };
            GUI.Label(new Rect(x + 4f, canvas.y + 2f, 80f, 14f), $"▲ {upgrades}", labelStyle);
        }

        private void HandleScrubberInput(Rect canvas)
        {
            Event e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);

            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (e.button == 0 && canvas.Contains(e.mousePosition))
                    {
                        _draggingScrubber = true;
                        GUIUtility.hotControl = id;
                        SetScrubberFromMouse(canvas, e.mousePosition);
                        e.Use();
                    }
                    break;
                case EventType.MouseDrag:
                    if (_draggingScrubber && GUIUtility.hotControl == id)
                    {
                        SetScrubberFromMouse(canvas, e.mousePosition);
                        e.Use();
                    }
                    break;
                case EventType.MouseUp:
                    if (_draggingScrubber && GUIUtility.hotControl == id)
                    {
                        _draggingScrubber = false;
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;
            }
        }

        private void SetScrubberFromMouse(Rect canvas, Vector2 mouse)
        {
            scrubberT = Mathf.Clamp01((mouse.x - canvas.x) / canvas.width);
            Repaint();
        }

        private void DrawReadout(ProjectileSettings projectile, Rect outer)
        {
            int upgrades = Mathf.RoundToInt(scrubberT * TotalUpgradesMax);
            float avgLevel = scrubberT * MaxPerTrack;
            float levelPct = ProjectileSettings.ComputeEstimatedStop(
                projectile.upgradesDistributionAccrosslevels,
                projectile.distanceDropCurve,
                projectile.targetPercentMinMax,
                avgLevel, avgLevel, avgLevel,
                MaxPerTrack);

            string triesText = TriesValueAt(upgrades, out bool unreachable);
            string coinsText = _sim.valid ? _sim.firstTryCoins.ToString() : "—";

            Rect box = new Rect(outer.x, outer.yMax + 4f, outer.width, 46f);
            EditorGUI.DrawRect(box, new Color(0.10f, 0.10f, 0.12f));

            var primary = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.UpperCenter,
                fontSize = 13,
            };
            var secondary = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.LowerCenter,
                fontStyle = FontStyle.Italic,
            };
            if (unreachable) primary.normal.textColor = new Color(1f, 0.55f, 0.35f);

            GUI.Label(new Rect(box.x, box.y + 4f, box.width, 18f),
                $"Upgrades: {upgrades} / {TotalUpgradesMax}    |    Level reached: {levelPct:F1}%    |    Tries: {triesText}",
                primary);
            GUI.Label(new Rect(box.x, box.y + 24f, box.width, 16f),
                $"~{coinsText} coins on first try   (distance income only — pickups & gem-priced upgrades excluded)",
                secondary);
        }

        private string TriesLabelAt(int upgradeCount)
        {
            if (!_sim.valid || _sim.triesByUpgradeCount == null) return "—";
            if (upgradeCount < 0 || upgradeCount >= _sim.triesByUpgradeCount.Length) return "—";
            int t = _sim.triesByUpgradeCount[upgradeCount];
            return t < 0 ? "—" : $"~{t} tries";
        }

        private string TriesValueAt(int upgradeCount, out bool unreachable)
        {
            unreachable = false;
            if (!_sim.valid || _sim.triesByUpgradeCount == null) return "—";
            if (upgradeCount < 0 || upgradeCount >= _sim.triesByUpgradeCount.Length) return "—";
            int t = _sim.triesByUpgradeCount[upgradeCount];
            if (t < 0) { unreachable = true; return "unreachable"; }
            return t.ToString();
        }

        private void OnDestroy()
        {
            if (gameplaySettings != null) AssetDatabase.SaveAssets();
        }
    }
}
#endif
