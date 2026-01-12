using System.Collections.Generic;
using UnityEngine;

namespace BasicCore.BasicDebug
{
    public enum LogFilter { Low, Medium, High, Critical }

    public sealed class DebugValue : MonoBehaviour
    {
        private static DebugValue instance;

        // ----------------------------------------------------
        // SCREEN OVERLAY DATA
        // ----------------------------------------------------
        private static readonly List<string> tempMessages = new();
        private static readonly Dictionary<int, string> persistentMessages = new();
        private static readonly List<string> drawBuffer = new();
        private GUIStyle style;

        // ----------------------------------------------------
        // PUBLIC API - SCREEN OVERLAY
        // ----------------------------------------------------
        public static void WriteToScreen(string value)
        {
            EnsureInstance();
            tempMessages.Add(value);
        }

        public static void WriteToScreen(int index, string value)
        {
            EnsureInstance();
            persistentMessages[index] = value;
        }

        public static void Remove(int index) => persistentMessages.Remove(index);

        public static void ClearAll()
        {
            tempMessages.Clear();
            persistentMessages.Clear();
        }

        // ----------------------------------------------------
        // PUBLIC API - CONSOLE LOGGING
        // ----------------------------------------------------

        /// <summary>
        /// Main logging method. Defaults to Low filter.
        /// </summary>
        public static void Log(string message, LogFilter filter = LogFilter.Low, object sender = null)
        {
            if (!Application.isEditor) return;

            string colorCode = GetColorForFilter(filter);
            string senderText = sender != null ? $" sender: {sender}" : "";
            string productPrefix = AbreviateName(Application.productName);
            
            // We verify the filter using a specific tag pattern [FILTER:EnumName] so the Editor Window can parse it easily.
            // The tag is hidden inside the first color block to keep the console clean-ish, 
            // or we can make it part of the visible log. 
            
            // Format: [FILTER:Low] <color>...
            string finalLog = $"[FILTER:{filter}]<color={colorCode}> {productPrefix}_{message}{senderText}</color>";

            // We use Debug.Log for Low/Med/High so they don't pause the editor, 
            // but use LogError for Critical to highlight it (optional, can just use Log).
            if (filter == LogFilter.Critical)
                Debug.LogError(finalLog);
            else if (filter == LogFilter.High)
                Debug.LogWarning(finalLog);
            else
                Debug.Log(finalLog);
        }

        // Overload to allow just passing an object sender without filter (defaults to low)
        public static void Log(string message, object sender)
        {
            Log(message, LogFilter.Low, sender);
        }

        // ----------------------------------------------------
        // INTERNAL HELPERS
        // ----------------------------------------------------
        private static string GetColorForFilter(LogFilter filter)
        {
            return filter switch
            {
                LogFilter.Low => "green",
                LogFilter.Medium => "yellow",
                LogFilter.High => "orange", // Red is usually reserved for Critical/Error
                LogFilter.Critical => "magenta",
                _ => "white"
            };
        }

        private static string AbreviateName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "APP";
            if (name.Length <= 10 && !name.Contains(" ")) return name;

            string[] words = name.Split(' ');
            string abbreviation = "";
            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word)) abbreviation += char.ToUpper(word[0]);
            }
            return abbreviation;
        }

        private static void EnsureInstance()
        {
            if (instance != null) return;
            var go = new GameObject("~DebugValueOverlay");
            go.hideFlags = HideFlags.HideAndDontSave;
            instance = go.AddComponent<DebugValue>();
            DontDestroyOnLoad(go);
        }

        // ----------------------------------------------------
        // UNITY LIFECYCLE
        // ----------------------------------------------------
        private void Awake()
        {
            style = new GUIStyle
            {
                fontSize = 24,
                normal = { textColor = Color.white },
                alignment = TextAnchor.UpperLeft
            };
        }

        private void Update()
        {
            drawBuffer.Clear();
            foreach (var kv in persistentMessages) drawBuffer.Add(kv.Value);
            drawBuffer.AddRange(tempMessages);
            tempMessages.Clear();
        }

        private void OnGUI()
        {
            if (drawBuffer.Count == 0) return;

            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity,
                new Vector3(Screen.width / (float)Display.main.renderingWidth, Screen.height / (float)Display.main.renderingHeight, 1f));

            float y = 10f;
            for (int i = 0; i < drawBuffer.Count; i++)
            {
                GUI.Label(new Rect(10f, y, 2000f, 30f), drawBuffer[i], style);
                y += 25f;
            }
        }
    }
}