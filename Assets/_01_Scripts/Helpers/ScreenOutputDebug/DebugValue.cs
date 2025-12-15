using System.Collections.Generic;
using UnityEngine;

namespace BasicCore.Helpers.ScreenOutputDebug
{
    public sealed class DebugValue : MonoBehaviour
    {
        private static DebugValue instance;

        // Temporary messages, cleared each frame
        private static readonly List<string> tempMessages = new();
    
        // Persistent keyed messages
        private static readonly Dictionary<int, string> persistentMessages = new();

        // Draw buffer (pooled)
        private static readonly List<string> drawBuffer = new();

        private GUIStyle style;

        // ----------------------------------------------------
        // PUBLIC API
        // ----------------------------------------------------

        /// <summary>Temporary message, cleared each frame.</summary>
        public static void WriteToScreen(string value)
        {
            EnsureInstance();
            tempMessages.Add(value);
        }

        /// <summary>Persistent message under unique index, stays until overwritten.</summary>
        public static void WriteToScreen(int index, string value)
        {
            EnsureInstance();
            persistentMessages[index] = value;
        }

        /// <summary>Remove a persistent message by index.</summary>
        public static void Remove(int index)
        {
            persistentMessages.Remove(index);
        }

        /// <summary>Clear all messages (persistent + temp).</summary>
        public static void ClearAll()
        {
            tempMessages.Clear();
            persistentMessages.Clear();
        }

        // ----------------------------------------------------
        // INTERNAL LIFECYCLE
        // ----------------------------------------------------

        private static void EnsureInstance()
        {
            if (instance != null) return;

            var go = new GameObject("~DebugValueOverlay");
            go.hideFlags = HideFlags.HideAndDontSave;
            instance = go.AddComponent<DebugValue>();
            DontDestroyOnLoad(go);
        }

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

            // Draw persistent messages first (stable order by key)
            foreach (var kv in persistentMessages)
            {
                drawBuffer.Add(kv.Value);
            }

            // Draw temp messages after persistent ones
            drawBuffer.AddRange(tempMessages);

            // Clear temp messages for next frame
            tempMessages.Clear();
        }

        private void OnGUI()
        {
            // Device Simulator safe
            GUI.matrix = Matrix4x4.TRS(
                Vector3.zero,
                Quaternion.identity,
                new Vector3(
                    Screen.width / (float)Display.main.renderingWidth,
                    Screen.height / (float)Display.main.renderingHeight,
                    1f)
            );

            float y = 10f;

            for (int i = 0; i < drawBuffer.Count; i++)
            {
                GUI.Label(
                    new Rect(10f, y, 2000f, 22f),
                    drawBuffer[i],
                    style
                );
                y += 20f;
            }
        }
    }
}
