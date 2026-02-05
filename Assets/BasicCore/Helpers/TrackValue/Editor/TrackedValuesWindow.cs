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
            public UnityEngine.Object target;
            public MemberInfo member;
        }

        private static readonly List<TrackedMember> tracked = new();
        private Vector2 scroll;

        [MenuItem("Tools/Tracked Values")]
        public static void Open()
        {
            GetWindow<TrackedValuesWindow>("Tracked Values");
            Refresh();
        }

        private void OnEnable()
        {
            EditorApplication.playModeStateChanged += _ => Refresh();
            EditorSceneManager.sceneLoaded += OnSceneLoaded;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            Refresh();
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= _ => Refresh();
            EditorSceneManager.sceneLoaded -= OnSceneLoaded;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Refresh();
        }

        private void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            Refresh();
        }

        private static void Refresh()
        {
            tracked.Clear();

            var objects = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

            foreach (var obj in objects)
            {
                if (obj.hideFlags != HideFlags.None)
                    continue;

                var type = obj.GetType();

                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                foreach (var field in type.GetFields(flags))
                {
                    if (field.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember
                        {
                            target = obj,
                            member = field
                        });
                    }
                }

                foreach (var prop in type.GetProperties(flags))
                {
                    if (!prop.CanRead) continue;

                    if (prop.IsDefined(typeof(TrackValueAttribute), true))
                    {
                        tracked.Add(new TrackedMember
                        {
                            target = obj,
                            member = prop
                        });
                    }
                }
            }
        }

        private void OnGUI()
        {
            if (!EditorApplication.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to track values.", MessageType.Info);
                return;
            }

            if (tracked.Count == 0)
            {
                EditorGUILayout.HelpBox("No [TrackValue] attributes found.", MessageType.Warning);
                return;
            }

            scroll = EditorGUILayout.BeginScrollView(scroll);

            for (int i = 0; i < tracked.Count; i++)
            {
                var entry = tracked[i];

                object value = null;

                try
                {
                    if (entry.member is FieldInfo f)
                        value = f.GetValue(entry.target);
                    else if (entry.member is PropertyInfo p)
                        value = p.GetValue(entry.target);
                }
                catch
                {
                    value = "ERROR";
                }

                if (entry.target != null)
                {
                    EditorGUILayout.LabelField(
                        $"{i}. {entry.target.name}.{entry.member.Name}",
                        value != null ? value.ToString() : "null"
                    );
                }
            }

            EditorGUILayout.EndScrollView();

            if (GUILayout.Button("Refresh"))
                Refresh();

            Repaint(); // live updating
        }
    }
}
