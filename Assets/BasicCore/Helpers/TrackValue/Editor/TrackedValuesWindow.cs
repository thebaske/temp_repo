using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BasicCore.Helpers.TrackValue.Editor
{
    public class TrackedValuesWindow : EditorWindow
    {
        private struct TrackedMember
        {
            public MonoBehaviour target;
            public MemberInfo member;
        }

        private readonly List<TrackedMember> tracked = new();
        private Vector2 scroll;

        // COLUMN RESIZING VARIABLES
        private float nameColumnWidth = 150f; // Default width
        private bool isResizing = false;
        private const float MIN_WIDTH = 50f;

        [MenuItem("Tools/Tracked Values")]
        public static void Open()
        {
            GetWindow<TrackedValuesWindow>("Tracked Values");
        }

        private void OnEnable()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorSceneManager.sceneLoaded += OnSceneLoaded;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            RequestRefresh();
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorSceneManager.sceneLoaded -= OnSceneLoaded;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            tracked.Clear();
        }

        private void OnPlayModeChanged(PlayModeStateChange state) => RequestRefresh();
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => RequestRefresh();
        private void OnSceneOpened(Scene scene, OpenSceneMode mode) => RequestRefresh();

        private void RequestRefresh()
        {
            EditorApplication.delayCall -= PerformRefresh;
            EditorApplication.delayCall += PerformRefresh;
        }

        private void PerformRefresh()
        {
            tracked.Clear();

            var objects = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

            foreach (var obj in objects)
            {
                if (obj == null) continue;
                if (obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave) continue;
                if (EditorUtility.IsPersistent(obj.transform.root.gameObject)) continue;
                if (!obj.gameObject.scene.IsValid()) continue;

                var type = obj.GetType();
                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                foreach (var field in type.GetFields(flags))
                {
                    if (field.IsDefined(typeof(TrackValueAttribute), true))
                        tracked.Add(new TrackedMember { target = obj, member = field });
                }

                foreach (var prop in type.GetProperties(flags))
                {
                    if (!prop.CanRead) continue;
                    if (prop.IsDefined(typeof(TrackValueAttribute), true))
                        tracked.Add(new TrackedMember { target = obj, member = prop });
                }
            }
            Repaint();
        }

        private void OnGUI()
        {
            int dynamicCount = TrackValue.Entries.Count;
            int totalCount = tracked.Count + dynamicCount;

            // 1. TOOLBAR
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton)) PerformRefresh();
            GUILayout.FlexibleSpace();
            GUILayout.Label($"{totalCount} Items", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            // 2. RESIZE LOGIC
            // We handle this before drawing the scroll view so the cursor updates smoothly
            HandleResize();

            if (totalCount == 0)
            {
                EditorGUILayout.HelpBox("No tracked values in Play Mode.", MessageType.Info);
                return;
            }

            // 3. LIST OF ITEMS
            scroll = EditorGUILayout.BeginScrollView(scroll);

            // Attribute-tracked values
            for (int i = 0; i < tracked.Count; i++)
            {
                var entry = tracked[i];
                if (entry.target == null) continue;

                DrawResizableRow(entry);
            }

            // Dynamic values
            if (dynamicCount > 0)
            {
                if (tracked.Count > 0)
                    DrawSeparator("Dynamic");

                foreach (var kvp in TrackValue.Entries)
                {
                    DrawDynamicRow(kvp.Value);
                }
            }

            EditorGUILayout.EndScrollView();

            // 4. DRAW SPLITTER VISUAL (Optional overlay line to show where the split is)
            // We draw a thin line over the scroll view to indicate the column separation
            EditorGUI.DrawRect(new Rect(nameColumnWidth, 0, 1, position.height), new Color(0.1f, 0.1f, 0.1f, 0.3f));

            if (EditorApplication.isPlaying) Repaint();
        }

        private void HandleResize()
        {
            // Create a rect that represents the "grab zone" for the splitter
            // It is a thin vertical strip at the 'nameColumnWidth' position
            Rect resizeRect = new Rect(nameColumnWidth - 2f, 0, 5f, position.height);

            EditorGUIUtility.AddCursorRect(resizeRect, MouseCursor.ResizeHorizontal);

            Event current = Event.current;

            if (current.type == EventType.MouseDown && resizeRect.Contains(current.mousePosition))
            {
                isResizing = true;
                current.Use(); // Consume event
            }
            else if (current.type == EventType.MouseDrag && isResizing)
            {
                nameColumnWidth += current.delta.x;
                // Clamp to prevent it from disappearing or taking over the whole screen
                nameColumnWidth = Mathf.Clamp(nameColumnWidth, MIN_WIDTH, position.width - MIN_WIDTH);
                Repaint();
            }
            else if (current.type == EventType.MouseUp)
            {
                isResizing = false;
            }
        }

        private void DrawResizableRow(TrackedMember entry)
        {
            EditorGUILayout.BeginHorizontal();

            // 1. BUTTON: Variable Name (Variable Width based on resize)
            string varName = entry.member.Name;
            GUIContent btnContent = new GUIContent(varName, $"Object: {entry.target.name} | Type: {entry.target.GetType().Name}");

            // We enforce the width here
            if (GUILayout.Button(btnContent, EditorStyles.miniButton, GUILayout.Width(nameColumnWidth)))
            {
                Selection.activeObject = entry.target;
                EditorGUIUtility.PingObject(entry.target);
            }

            // 2. VALUE: Takes up remaining space
            string valueStr = GetValueSafe(entry);
            EditorGUILayout.TextField(valueStr);

            EditorGUILayout.EndHorizontal();
        }

        private void DrawDynamicRow(TrackValue.DynamicEntry entry)
        {
            EditorGUILayout.BeginHorizontal();

            // 1. BUTTON: Value Name
            string tooltip = entry.sender != null
                ? $"Object: {entry.sender.name} | Type: {entry.sender.GetType().Name}"
                : "Dynamic value (no sender)";

            GUIContent btnContent = new GUIContent(entry.name, tooltip);

            if (GUILayout.Button(btnContent, EditorStyles.miniButton, GUILayout.Width(nameColumnWidth)))
            {
                if (entry.sender != null)
                {
                    Selection.activeObject = entry.sender;
                    EditorGUIUtility.PingObject(entry.sender);
                }
            }

            // 2. VALUE: Takes up remaining space
            EditorGUILayout.TextField(entry.value);

            EditorGUILayout.EndHorizontal();
        }

        private void DrawSeparator(string label)
        {
            EditorGUILayout.Space(2);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(label, EditorStyles.miniBoldLabel, GUILayout.Width(nameColumnWidth));
            var rect = GUILayoutUtility.GetRect(0, 1, GUILayout.ExpandWidth(true));
            rect.y += 5;
            EditorGUI.DrawRect(rect, new Color(0.3f, 0.3f, 0.3f, 0.5f));
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(2);
        }

        private string GetValueSafe(TrackedMember entry)
        {
            try
            {
                object val = null;
                if (entry.member is FieldInfo f) val = f.GetValue(entry.target);
                else if (entry.member is PropertyInfo p) val = p.GetValue(entry.target);
                return val != null ? val.ToString() : "null";
            }
            catch { return "Error"; }
        }
    }
}
