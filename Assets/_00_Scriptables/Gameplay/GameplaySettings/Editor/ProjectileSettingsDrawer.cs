#if UNITY_EDITOR
using _00_Scriptables.Gameplay.GameplaySettings;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings.Editor
{
    public class ProjectileSettingsDrawer : OdinValueDrawer<ProjectileSettings>
    {
        private const float MaxLevel = 65f;
        private GUIStyle _debugStyle;
        private GUIStyle _headerStyle;

        private void EnsureStyles()
        {
            if (_debugStyle == null)
            {
                _debugStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    normal = { textColor = new Color(0.2f, 0.85f, 0.4f) },
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleRight,
                    fontSize = 11
                };
            }

            if (_headerStyle == null)
            {
                _headerStyle = new GUIStyle(EditorStyles.helpBox)
                {
                    richText = true,
                    fontSize = 10,
                    padding = new RectOffset(6, 6, 4, 4)
                };
            }
        }

        protected override void DrawPropertyLayout(GUIContent label)
        {
            EnsureStyles();
            var settings = this.ValueEntry.SmartValue;
            bool debugActive = settings.EnableDebug && settings.upgradesDistributionAccrosslevels != null;

            for (int i = 0; i < this.Property.Children.Count; i++)
            {
                var child = this.Property.Children[i];
                child.Draw();

                // Draw level summary header right after the debug toggle
                if (child.Name == "d_board" && debugActive)
                {
                    DrawDebugHeader(settings);
                }

                if (debugActive)
                {
                    TryDrawDebugPreview(settings, child);
                }
            }
        }

        private void DrawDebugHeader(ProjectileSettings settings)
        {
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField(
                $"<b>Debug Preview</b>  |  Slingshot: <b>{(int)settings.d_SlingShot}</b>  |  Glider: <b>{(int)settings.d_Glider}</b>  |  Board: <b>{(int)settings.d_board}</b>",
                _headerStyle);
            EditorGUILayout.Space(2);
        }

        private void TryDrawDebugPreview(ProjectileSettings settings, InspectorProperty child)
        {
            float debugLevel;
            bool reversed = false;
            string tag;

            switch (child.Name)
            {
                case "launchPowerBaseMinMax":
                    debugLevel = settings.d_SlingShot;
                    reversed = true;
                    tag = "Sling";
                    break;
                case "uplift_Normal_TimeMinMax":
                case "uplift_Launch_TimeMinMax":
                case "uplift_Launch_ForceMinMax":
                case "airDropMinMax":
                case "airSpendBaseMinMax":
                    debugLevel = settings.d_Glider;
                    tag = "Glider";
                    break;
                case "velocitySpendBaseMinMax":
                case "waterSpendBaseMinMax":
                case "sandSpendBaseMinMax":
                case "uphillSpendBaseMinMax":
                    debugLevel = settings.d_board;
                    tag = "Board";
                    break;
                default:
                    return;
            }

            if (child.ValueEntry?.WeakSmartValue is not Vector2 minMax) return;

            float t = Mathf.Clamp01(debugLevel / MaxLevel);
            float curveValue = settings.upgradesDistributionAccrosslevels.Evaluate(t);
            float result = reversed
                ? Mathf.Lerp(minMax.y, minMax.x, curveValue)
                : Mathf.Lerp(minMax.x, minMax.y, curveValue);

            // Overlay the computed value right-aligned in the label area of the property
            Rect rect = GUILayoutUtility.GetLastRect();
            float labelWidth = EditorGUIUtility.labelWidth;
            Rect debugRect = new Rect(rect.x, rect.y, labelWidth - 4, rect.height);
            EditorGUI.LabelField(debugRect, $"= {result:F3}", _debugStyle);
        }
    }
}
#endif
