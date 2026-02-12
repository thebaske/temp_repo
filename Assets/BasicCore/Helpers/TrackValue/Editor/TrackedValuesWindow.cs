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

            // Get all objects, including inactive ones
            var objects = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

            foreach (var obj in objects)
            {
                if (obj == null) continue;

                // 1. Skip internal Unity flags
                if (obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave)
                    continue;

                // 2. Skip Prefab Assets (Project view) to prevent duplicates
                if (EditorUtility.IsPersistent(obj.transform.root.gameObject))
                    continue;

                // 3. Skip objects in invalid scenes (unloaded/destroying)
                if (!obj.gameObject.scene.IsValid())
                    continue;

                var type = obj.GetType();
                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                // Get Fields
                foreach (var field in type.GetFields(flags))
                {
                    if (field.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember { target = obj, member = field });
                    }
                }

                // Get Properties
                foreach (var prop in type.GetProperties(flags))
                {
                    if (!prop.CanRead) continue;
                    if (prop.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember { target = obj, member = prop });
                    }
                }
            }

            Repaint();
        }

        private void OnGUI()
        {
            // Simple toolbar to refresh manually if needed
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
            {
                PerformRefresh();
            }

            if (tracked.Count == 0)
            {
                EditorGUILayout.HelpBox("No tracked values in Play Mode.", MessageType.Info);
                return;
            }

            scroll = EditorGUILayout.BeginScrollView(scroll);

            for (int i = 0; i < tracked.Count; i++)
            {
                var entry = tracked[i];

                if (entry.target == null) continue;

                DrawCompactRow(entry);
            }

            EditorGUILayout.EndScrollView();

            if (EditorApplication.isPlaying)
            {
                Repaint();
            }
        }

        private void DrawCompactRow(TrackedMember entry)
        {
            EditorGUILayout.BeginHorizontal();

            // 1. BUTTON: Variable Name (Width 50)
            // Clicking selects the object. 
            // Tooltip shows the object name so you know what you are selecting.
            string varName = entry.member.Name;
            GUIContent btnContent = new GUIContent(varName, $"Object: {entry.target.name}");

            if (GUILayout.Button(btnContent, GUILayout.Width(150)))
            {
                Selection.activeObject = entry.target;
                EditorGUIUtility.PingObject(entry.target);
            }

            // 2. VALUE: Takes up remaining space
            string valueStr = GetValueSafe(entry);
            EditorGUILayout.TextField(valueStr);

            EditorGUILayout.EndHorizontal();
        }

        private string GetValueSafe(TrackedMember entry)
        {
            try
            {
                object val = null;
                if (entry.member is FieldInfo f)
                    val = f.GetValue(entry.target);
                else if (entry.member is PropertyInfo p)
                    val = p.GetValue(entry.target);

                return val != null ? val.ToString() : "null";
            }
            catch
            {
                return "Error";
            }
        }
    }
}