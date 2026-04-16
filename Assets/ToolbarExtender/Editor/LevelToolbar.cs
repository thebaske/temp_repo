#if UNITY_EDITOR

using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityToolbarExtender;
using System.IO;
using _01_Scripts.GameDataSystemScripts;
using UnityEditor.SceneManagement;
using Debug = UnityEngine.Debug;

internal static class ToolbarStyles
{
    public static readonly GUIStyle ButtonStyle;
    public static readonly GUIStyle InputStyle;
    public static readonly GUIStyle SmallButtonStyle;

    static ToolbarStyles()
    {
        ButtonStyle = new GUIStyle("Command")
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            imagePosition = ImagePosition.ImageAbove,
            fontStyle = FontStyle.Normal,
            fixedWidth = 75
        };
        InputStyle = new GUIStyle("Command")
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            imagePosition = ImagePosition.ImageAbove,
            fontStyle = FontStyle.Normal,
            fixedWidth = 25
        };
        SmallButtonStyle = new GUIStyle("Command")
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            imagePosition = ImagePosition.ImageAbove,
            fontStyle = FontStyle.Normal,
            fixedWidth = 18
        };
    }
}


[InitializeOnLoad]
public class LevelToolbar
{
    private static readonly Texture TexL;
    private static readonly Texture TexR;
    private static string _text;
    private static IntValue CustomLevel;
    private static BoolValue LoadCustomLevel;
    
    static LevelToolbar()
    {
        CustomLevel = Resources.Load<IntValue>("CustomLevel");
        LoadCustomLevel = Resources.Load<BoolValue>("LoadCustomLevel");
        _text = CustomLevel.Value.ToString();

        // These textures are loaded from Assets/Editor Default Resources
        TexL = (Texture)EditorGUIUtility.Load("arrowL.png");
        TexR = (Texture)EditorGUIUtility.Load("arrowR.png");
        ToolbarExtender.RightToolbarGUI.Add(OnToolbarGUI);
        
        EditorApplication.update += OnEditorUpdate;
    }

    private static void Play()
    {
        if (EditorApplication.isPlaying)
            EditorApplication.isPlaying = false;
        else
        {
            EditorSceneManager.OpenScene(EditorBuildSettings.scenes[0].path);
            EditorApplication.isPlaying = true;
        }
    }

    private static void OnToolbarGUI()
    {
        GUILayout.FlexibleSpace();

        PlayLevel();
        DeletePrefs();
        StepOnHold();
        Changelog();
    }

    private static void PlayLevel()
    {
        if (GUILayout.Button(new GUIContent("Play", "Play selected level"), ToolbarStyles.ButtonStyle))
        {
            _text = GUILayout.TextField(_text, ToolbarStyles.InputStyle);
            CustomLevel.Value = int.Parse(_text);
            LoadCustomLevel.Value = true;
            Play();
        }

        if (GUILayout.Button(new GUIContent(null, TexL, "Load previous level"), ToolbarStyles.SmallButtonStyle))
        {
            if (CustomLevel.Value > 1)
                CustomLevel.Value--;
            _text = CustomLevel.Value.ToString();
        }

        _text = GUILayout.TextField(_text, ToolbarStyles.InputStyle);

        if (GUILayout.Button(new GUIContent(null, TexR, "Load next level"), ToolbarStyles.SmallButtonStyle))
        {
            CustomLevel.Value++;
            _text = CustomLevel.Value.ToString();
        }
    }

    private static void DeletePrefs()
    {
        if (!GUILayout.Button(new GUIContent("Clear Save", "Delete PlayerPrefs and ES3 Path"), ToolbarStyles.ButtonStyle)) return;

        PlayerPrefs.DeleteAll();
        
        System.IO.DirectoryInfo di = new DirectoryInfo(Application.persistentDataPath);

        foreach (FileInfo file in di.GetFiles())
            file.Delete();
        foreach (DirectoryInfo dir in di.GetDirectories())
            dir.Delete(true);
        
        Debug.Log($"<color=purple>PlayerPrefs deleted</color>");
    }
    
    private static bool isStepping = false;
    private static float holdDelay = 0f;
    private static float holdTimer = 0f;
    private static double lastUpdateTime = 0;
    
    private static void StepOnHold()
    {
        Rect buttonRect = GUILayoutUtility.GetRect(new GUIContent("Step"), ToolbarStyles.ButtonStyle);
        
        if (Event.current.type == EventType.Repaint)
        {
            ToolbarStyles.ButtonStyle.Draw(buttonRect, new GUIContent("Step", "When game is paused hold or press to step a frame"), false, false, false, false);
        }

        if (Event.current.type == EventType.MouseDown && buttonRect.Contains(Event.current.mousePosition))
        {
            isStepping = true;
            holdTimer = 0f;
            lastUpdateTime = EditorApplication.timeSinceStartup;
            Event.current.Use();
        }

        if (Event.current.type == EventType.MouseUp)
        {
            isStepping = false;
        }
    }

    private static void Changelog()
    {
        if (GUILayout.Button(new GUIContent("Changelog", "Open Changelog"), ToolbarStyles.ButtonStyle))
        {
            string path = Path.Combine(Application.dataPath, "changelog.txt");

            if (!File.Exists(path))
            {
                UnityEngine.Debug.LogError("File not found: " + path);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
    }

    private static void OnEditorUpdate()
    {
        if (isStepping)
        {
            holdTimer += (float)(EditorApplication.timeSinceStartup - lastUpdateTime);
            lastUpdateTime = EditorApplication.timeSinceStartup;
            if (holdTimer >= holdDelay)
            {
                EditorApplication.Step();
                holdTimer = 0f;
            }
        }
    }
}

#endif