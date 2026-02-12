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
            public string sceneName; // Added to help debug where objects come from
        }

        // CHANGED: Removed 'static' so the list is specific to this window instance.
        // This prevents stale data if the window is closed and reopened.
        private readonly List<TrackedMember> tracked = new();
        private Vector2 scroll;

        [MenuItem("Tools/Tracked Values")]
        public static void Open()
        {
            GetWindow<TrackedValuesWindow>("Tracked Values");
            // No need to call RequestRefresh here, OnEnable handles it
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

        private void OnPlayModeChanged(PlayModeStateChange state)
        {
            // Refresh on all state changes to ensure we catch the moment the scene constructs
            RequestRefresh();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => RequestRefresh();
        private void OnSceneOpened(Scene scene, OpenSceneMode mode) => RequestRefresh();

        private void RequestRefresh()
        {
            // Use EditorApplication.delayCall to wait until the frame is settled
            // This prevents refreshing while the scene is half-destroyed/loaded
            EditorApplication.delayCall -= PerformRefresh;
            EditorApplication.delayCall += PerformRefresh;
        }

        private void PerformRefresh()
        {
            tracked.Clear();

            // FindObjectsOfTypeAll gets everything (Scene objects + Prefab Assets)
            var objects = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

            foreach (var obj in objects)
            {
                // SAFETY CHECKS
                if (obj == null) continue;
                
                // 1. Skip internal Unity objects (hidden/internal)
                if (obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave)
                    continue;

                // 2. THE FIX: Skip Prefabs/Assets
                // EditorUtility.IsPersistent returns true if the object is an asset on disk
                if (EditorUtility.IsPersistent(obj.transform.root.gameObject))
                    continue;

                // 3. Skip objects not in a valid scene (clean up stray references)
                if (!obj.gameObject.scene.IsValid())
                    continue;

                var type = obj.GetType();
                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                // Scan Fields
                foreach (var field in type.GetFields(flags))
                {
                    if (field.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember
                        {
                            target = obj,
                            member = field,
                            sceneName = obj.gameObject.scene.name
                        });
                    }
                }

                // Scan Properties
                foreach (var prop in type.GetProperties(flags))
                {
                    if (!prop.CanRead) continue;

                    if (prop.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember
                        {
                            target = obj,
                            member = prop,
                            sceneName = obj.gameObject.scene.name
                        });
                    }
                }
            }

            Repaint();
        }

        private void OnGUI()
        {
            DrawToolbar();

            // Check play mode
            if (!EditorApplication.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to track values.", MessageType.Info);
                return;
            }

            if (tracked.Count == 0)
            {
                EditorGUILayout.HelpBox("No [TrackValue] attributes found in the active scene.", MessageType.Warning);
                if (GUILayout.Button("Force Refresh")) PerformRefresh();
                return;
            }

            DrawTrackedList();
            
            // Force repaint for live value updates
            if (EditorApplication.isPlaying)
                Repaint();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh List", EditorStyles.toolbarButton))
            {
                PerformRefresh();
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label($"Tracking {tracked.Count} items", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        private void DrawTrackedList()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);

            for (int i = 0; i < tracked.Count; i++)
            {
                var entry = tracked[i];

                // If object was destroyed (scene change), skip drawing
                if (entry.target == null) continue;

                DrawEntry(i, entry);
                
                // Draw a separator
                if (i < tracked.Count - 1)
                {
                    EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), new Color(0.1f, 0.1f, 0.1f, 0.2f));
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawEntry(int index, TrackedMember entry)
        {
            EditorGUILayout.BeginHorizontal();

            // Left: Object Name & Scene
            using (new EditorGUI.DisabledScope(true)) // Make read-only visual
            {
                // Display Format: [SceneName] ObjectName
                string label = $"[{entry.sceneName}] {entry.target.name}";
                EditorGUILayout.LabelField(new GUIContent(label, "Object Context"), GUILayout.Width(180));
            }

            // Middle: Select Button
            if (GUILayout.Button("Select", EditorStyles.miniButton, GUILayout.Width(50)))
            {
                Selection.activeObject = entry.target;
                EditorGUIUtility.PingObject(entry.target);
            }

            // Right: The Value
            object value = GetValueSafe(entry);
            string valueStr = value != null ? value.ToString() : "null";
            
            // Highlight value if it changes (optional polish) or just display standard
            EditorGUILayout.TextField(
                $"{entry.member.Name}", 
                valueStr
            );

            EditorGUILayout.EndHorizontal();
        }

        private object GetValueSafe(TrackedMember entry)
        {
            try
            {
                if (entry.member is FieldInfo f)
                    return f.GetValue(entry.target);
                if (entry.member is PropertyInfo p)
                    return p.GetValue(entry.target);
            }
            catch
            {
                return "Err";
            }
            return null;
        }
    }
}