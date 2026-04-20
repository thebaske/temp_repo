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

        private SerializedObject _so;
        private SerializedProperty _curveProp;
        private bool _draggingScrubber;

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
            if (_so.ApplyModifiedProperties()) Repaint();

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
                }
            }
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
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

            Rect outer = EditorGUILayout.GetControlRect(false, 340f);

            const float leftPad = 52f;
            const float rightPad = 20f;
            const float topPad = 26f;
            const float bottomPad = 48f;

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
            for (int i = 0; i <= 4; i++)
            {
                float x = canvas.x + canvas.width * (i / 4f);
                GUI.Label(new Rect(x - 30f, canvas.yMax + 4f, 60f, 14f), upgradeTicks[i].ToString(), center);
            }
            GUI.Label(
                new Rect(canvas.x, canvas.yMax + 20f, canvas.width, 14f),
                "Upgrade count (0 → 195)",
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

            Rect box = new Rect(outer.x, outer.yMax + 4f, outer.width, 28f);
            EditorGUI.DrawRect(box, new Color(0.10f, 0.10f, 0.12f));

            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 13
            };
            GUI.Label(box,
                $"Upgrades: {upgrades} / {TotalUpgradesMax}    |    Level reached: {levelPct:F1}%",
                style);
        }

        private void OnDestroy()
        {
            if (gameplaySettings != null) AssetDatabase.SaveAssets();
        }
    }
}
#endif
