#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScenePlayControl.Editor
{
    public class PlayControlWindow : EditorWindow
    {
        // --- State Variables ---
        private static string[] _sceneNames;
        private static string[] _scenePaths;
        private static int _selectedSceneIndex = 0;
    
        // We use EditorPrefs so the level number remembers itself after domain reload
        private string _levelText
        {
            get => EditorPrefs.GetString("PlayControl_LevelText", "0");
            set => EditorPrefs.SetString("PlayControl_LevelText", value);
        }

        // --- Stepping Logic Variables ---
        private bool _isStepping = false;
        private float _holdTimer = 0f;
        private double _lastUpdateTime = 0;
        private const float HoldDelay = 0.5f;

        [MenuItem("PlayControl/Play Control Window")]
        public static void ShowWindow()
        {
            GetWindow<PlayControlWindow>("Play Control");
        }

        private void OnEnable()
        {
            RefreshSceneList();
            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnGUI()
        {
            GUILayout.Space(10);
        
            // =========================================================
            // SECTION 1: SCENE SELECTION
            // =========================================================
            GUILayout.Label("Scene Loader", EditorStyles.boldLabel);

// Refresh button
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("↻", GUILayout.Width(25), GUILayout.Height(18)))
            {
                RefreshSceneList();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4);

// Horizontal row of scene buttons
            GUILayout.BeginHorizontal();

            string activeScenePath = SceneManager.GetActiveScene().path;

            for (int i = 0; i < _sceneNames.Length; i++)
            {
                bool isActive = (_scenePaths[i] == activeScenePath);

                // Save original GUI color
                Color oldColor = GUI.backgroundColor;

                // Highlight the currently loaded scene
                if (isActive)
                    GUI.backgroundColor = Color.yellow;

                if (GUILayout.Button(_sceneNames[i], GUILayout.Height(22)))
                {
                    _selectedSceneIndex = i;

                    if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    {
                        EditorSceneManager.OpenScene(_scenePaths[i]);
                    }
                }

                // Reset GUI color
                GUI.backgroundColor = oldColor;
            }

            GUILayout.EndHorizontal();


            DrawSeparator();

            // =========================================================
            // SECTION 2: PLAY CONTROLS
            // =========================================================
            GUILayout.Label("Game Controls", EditorStyles.boldLabel);
        
            GUILayout.BeginHorizontal();
            GUILayout.Label("Level:", GUILayout.Width(40));
            _levelText = EditorGUILayout.TextField(_levelText, GUILayout.Width(40));
        
            // Play (Fast - No Domain Reload)
            if (GUILayout.Button(new GUIContent("Play", "Play selected level (Fast)")))
            {
                Play(false);
            }

            // Play (Slow - Reload Domain)
            GUI.backgroundColor = new Color(1f, 0.7f, 0.7f); // Tint red
            if (GUILayout.Button(new GUIContent("Reload & Play", "Reload Domain and Play")))
            {
                Play(true);
            }
            GUI.backgroundColor = Color.white; // Reset color
            GUILayout.EndHorizontal();

            DrawSeparator();

            // =========================================================
            // SECTION 3: UTILITIES (Clear & Step)
            // =========================================================
            GUILayout.Label("Utilities", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();
        
            if (GUILayout.Button(new GUIContent("Clear Save", "Delete PlayerPrefs and Persistent Data")))
            {
                ClearAll();
            }

            // Step Button with Hold Logic
            DrawStepButton();

            GUILayout.EndHorizontal();
        }

        // ----------------------------------------------------------------------
        // LOGIC IMPLEMENTATIONS
        // ----------------------------------------------------------------------

        private void DrawStepButton()
        {
            Rect btnRect = GUILayoutUtility.GetRect(new GUIContent("Step"), "Button");
        
            // Draw the button manually so we can hijack the events
            if (Event.current.type == EventType.Repaint)
            {
                EditorStyles.miniButton.Draw(btnRect, new GUIContent("Step", "Hold to step forward"), false, false, _isStepping, false);
            }

            if (Event.current.type == EventType.MouseDown && btnRect.Contains(Event.current.mousePosition))
            {
                _isStepping = true;
                _holdTimer = 0f;
                _lastUpdateTime = EditorApplication.timeSinceStartup;
                EditorApplication.Step(); // Immediate step on click
                Event.current.Use();
            }

            if (Event.current.type == EventType.MouseUp || Event.current.type == EventType.MouseLeaveWindow)
            {
                _isStepping = false;
                Repaint(); // Force repaint to unpress the button visually
            }
        }

        private void OnEditorUpdate()
        {
            if (_isStepping && EditorApplication.isPlaying && EditorApplication.isPaused)
            {
                _holdTimer += (float)(EditorApplication.timeSinceStartup - _lastUpdateTime);
                _lastUpdateTime = EditorApplication.timeSinceStartup;

                if (_holdTimer >= HoldDelay)
                {
                    EditorApplication.Step();
                    _holdTimer = 0f; 
                }
            }
        }

        private void RefreshSceneList()
        {
            int sceneCount = SceneManager.sceneCountInBuildSettings; // +1 for Active Scene
            _sceneNames = new string[sceneCount];
            _scenePaths = new string[sceneCount];

            // Index 0 is always the currently active scene
            Scene activeScene = SceneManager.GetActiveScene();
            _sceneNames[0] = $"[Current] {activeScene.name}";
            _scenePaths[0] = activeScene.path;

            // Fill the rest from Build Settings
            for (int i = 0; i < sceneCount; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                _scenePaths[i] = path;
                string sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
                if (activeScene.name == sceneName)
                {
                    sceneName = "[CURRENT]" + sceneName;
                }
                _sceneNames[i] = sceneName;
            }
        }

        private void Play(bool reloadDomain)
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
            else
            {
                var options = reloadDomain ? EnterPlayModeOptions.None : EnterPlayModeOptions.DisableDomainReload;
                EditorSettings.enterPlayModeOptionsEnabled = !reloadDomain;
                EditorSettings.enterPlayModeOptions = options;

                // Optional: Logic to inject the Level ID into a ScriptableObject here using int.Parse(_levelText)

                if (EditorBuildSettings.scenes.Length > 0)
                {
                    // Open the first scene in build settings (usually the bootstrap/loading scene)
                    EditorSceneManager.OpenScene(EditorBuildSettings.scenes[0].path);
                    EditorApplication.isPlaying = true;
                }
                else
                {
                    Debug.LogError("No scenes in Build Settings!");
                }
            }
        }

        private static void ClearAll()
        {
            EditorSceneManager.OpenScene(EditorBuildSettings.scenes[1].path);
            PlayerPrefs.DeleteAll();

            // System.IO.DirectoryInfo di = new DirectoryInfo(Application.persistentDataPath);
            //
            // foreach (FileInfo file in di.GetFiles())
            //     file.Delete();
            // foreach (DirectoryInfo dir in di.GetDirectories())
            //     dir.Delete(true);

        
            Debug.Log("<color=purple>PlayerPrefs deleted</color>");
        }

        private void DrawSeparator()
        {
            GUILayout.Space(5);
            Rect rect = GUILayoutUtility.GetRect(10, 2, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 1));
            GUILayout.Space(5);
        }
    }
}
#endif