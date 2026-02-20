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
            public Object root;       // Unity Object for Undo, Selection, Ping
            public object instance;   // Actual object owning the member (may be a nested [Serializable] class)
            public MemberInfo member;
        }

        private readonly List<TrackedMember> tracked = new();
        private readonly List<TrackedMember> trackedProperties = new();
        private Vector2 scroll;

        // COLUMN RESIZING VARIABLES
        private float nameColumnWidth = 150f; // Default width
        private bool isResizing = false;
        private const float MIN_WIDTH = 50f;

        private const int MAX_NESTING_DEPTH = 5;

        [MenuItem("CoreTools/Tracked Values")]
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
            trackedProperties.Clear();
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
            trackedProperties.Clear();

            // Scan MonoBehaviours in the scene
            foreach (var obj in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                if (obj == null) continue;
                if (obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave) continue;
                if (EditorUtility.IsPersistent(obj.transform.root.gameObject)) continue;
                if (!obj.gameObject.scene.IsValid()) continue;

                ScanMembers(obj, obj, 0);
            }

            // Scan ScriptableObjects (assets and runtime instances)
            foreach (var so in Resources.FindObjectsOfTypeAll<ScriptableObject>())
            {
                if (so == null) continue;
                if (so.hideFlags == HideFlags.NotEditable || so.hideFlags == HideFlags.HideAndDontSave) continue;

                // Skip built-in Unity editor ScriptableObjects
                var type = so.GetType();
                if (type.Namespace != null && type.Namespace.StartsWith("UnityEditor")) continue;

                ScanMembers(so, so, 0);
            }

            Repaint();
        }

        private void ScanMembers(Object root, object instance, int depth)
        {
            if (instance == null || depth > MAX_NESTING_DEPTH) return;

            var type = instance.GetType();
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            foreach (var field in type.GetFields(flags))
            {
                if (field.IsDefined(typeof(TrackValueAttribute), true))
                    tracked.Add(new TrackedMember { root = root, instance = instance, member = field });
                if (field.IsDefined(typeof(TrackPropertyAttribute), true))
                    trackedProperties.Add(new TrackedMember { root = root, instance = instance, member = field });

                // Recurse into [Serializable] class fields
                if (IsSerializableNestedType(field.FieldType))
                {
                    try
                    {
                        var nested = field.GetValue(instance);
                        if (nested != null)
                            ScanMembers(root, nested, depth + 1);
                    }
                    catch { }
                }
            }

            foreach (var prop in type.GetProperties(flags))
            {
                if (!prop.CanRead) continue;
                if (prop.IsDefined(typeof(TrackValueAttribute), true))
                    tracked.Add(new TrackedMember { root = root, instance = instance, member = prop });
                if (prop.IsDefined(typeof(TrackPropertyAttribute), true))
                    trackedProperties.Add(new TrackedMember { root = root, instance = instance, member = prop });
            }
        }

        private static bool IsSerializableNestedType(System.Type type)
        {
            if (type == null || type.IsPrimitive || type == typeof(string) || type.IsEnum) return false;
            if (typeof(Object).IsAssignableFrom(type)) return false;
            return type.IsClass && type.IsDefined(typeof(System.SerializableAttribute), true);
        }

        private void OnGUI()
        {
            int dynamicCount = TrackValue.Entries.Count;
            int propertyCount = trackedProperties.Count;
            int totalCount = tracked.Count + dynamicCount + propertyCount;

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
                if (entry.root == null) continue;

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

            // Editable properties
            if (propertyCount > 0)
            {
                if (tracked.Count > 0 || dynamicCount > 0)
                    DrawSeparator("Properties");

                for (int i = 0; i < trackedProperties.Count; i++)
                {
                    var entry = trackedProperties[i];
                    if (entry.root == null) continue;

                    DrawPropertyRow(entry);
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
            GUIContent btnContent = new GUIContent(varName, GetTooltip(entry));

            // We enforce the width here
            if (GUILayout.Button(btnContent, EditorStyles.miniButton, GUILayout.Width(nameColumnWidth)))
            {
                Selection.activeObject = entry.root;
                EditorGUIUtility.PingObject(entry.root);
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

        private void DrawPropertyRow(TrackedMember entry)
        {
            EditorGUILayout.BeginHorizontal();

            // 1. BUTTON: Variable Name
            string varName = entry.member.Name;
            GUIContent btnContent = new GUIContent(varName, GetTooltip(entry));

            if (GUILayout.Button(btnContent, EditorStyles.miniButton, GUILayout.Width(nameColumnWidth)))
            {
                Selection.activeObject = entry.root;
                EditorGUIUtility.PingObject(entry.root);
            }

            // 2. EDITABLE VALUE
            System.Type valueType = GetMemberType(entry.member);
            object currentValue = GetMemberValue(entry);

            if (currentValue == null)
            {
                EditorGUILayout.TextField("null");
                EditorGUILayout.EndHorizontal();
                return;
            }

            // Check for [Range] attribute on the member
            var rangeAttr = entry.member.GetCustomAttribute<RangeAttribute>();

            EditorGUI.BeginChangeCheck();
            object newValue = currentValue;

            if (valueType == typeof(float))
            {
                float val = (float)currentValue;
                newValue = rangeAttr != null
                    ? EditorGUILayout.Slider(val, rangeAttr.min, rangeAttr.max)
                    : EditorGUILayout.FloatField(val);
            }
            else if (valueType == typeof(int))
            {
                int val = (int)currentValue;
                newValue = rangeAttr != null
                    ? EditorGUILayout.IntSlider(val, (int)rangeAttr.min, (int)rangeAttr.max)
                    : EditorGUILayout.IntField(val);
            }
            else if (valueType == typeof(bool))
            {
                newValue = EditorGUILayout.Toggle((bool)currentValue);
            }
            else if (valueType == typeof(string))
            {
                newValue = EditorGUILayout.TextField((string)currentValue);
            }
            else if (valueType == typeof(Vector2))
            {
                newValue = EditorGUILayout.Vector2Field(GUIContent.none, (Vector2)currentValue);
            }
            else if (valueType == typeof(Vector3))
            {
                newValue = EditorGUILayout.Vector3Field(GUIContent.none, (Vector3)currentValue);
            }
            else if (valueType == typeof(Color))
            {
                newValue = EditorGUILayout.ColorField((Color)currentValue);
            }
            else if (valueType.IsEnum)
            {
                newValue = EditorGUILayout.EnumPopup((System.Enum)currentValue);
            }
            else
            {
                // Fallback: read-only display for unsupported types
                EditorGUILayout.TextField(currentValue.ToString());
            }

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(entry.root, "Track Property Change");
                SetMemberValue(entry, newValue);
            }

            EditorGUILayout.EndHorizontal();
        }

        private static System.Type GetMemberType(MemberInfo member)
        {
            if (member is FieldInfo f) return f.FieldType;
            if (member is PropertyInfo p) return p.PropertyType;
            return typeof(object);
        }

        private static object GetMemberValue(TrackedMember entry)
        {
            try
            {
                if (entry.member is FieldInfo f) return f.GetValue(entry.instance);
                if (entry.member is PropertyInfo p) return p.GetValue(entry.instance);
            }
            catch { }
            return null;
        }

        private static void SetMemberValue(TrackedMember entry, object value)
        {
            try
            {
                if (entry.member is FieldInfo f)
                    f.SetValue(entry.instance, value);
                else if (entry.member is PropertyInfo p && p.CanWrite)
                    p.SetValue(entry.instance, value);
            }
            catch { }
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

        private static string GetTooltip(TrackedMember entry)
        {
            string kind = entry.root is ScriptableObject ? "Asset" : "Object";
            string ownerType = entry.instance.GetType().Name;
            // Show the nested type when the member lives inside a sub-object
            string nested = entry.instance != (object)entry.root ? $" ({ownerType})" : "";
            return $"{kind}: {entry.root.name}{nested} | Type: {entry.root.GetType().Name}";
        }

        private string GetValueSafe(TrackedMember entry)
        {
            try
            {
                object val = null;
                if (entry.member is FieldInfo f) val = f.GetValue(entry.instance);
                else if (entry.member is PropertyInfo p) val = p.GetValue(entry.instance);
                return val != null ? val.ToString() : "null";
            }
            catch { return "Error"; }
        }
    }
}
