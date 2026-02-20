using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace BasicCore.BasicDebug.Editor
{
    public class DebugConsoleWindow : EditorWindow
    {
        // ----------------------------------------------------
        // DATA STRUCTURES
        // ----------------------------------------------------
        private class LogEntry
        {
            public string Message;
            public LogFilter Filter;
            public string StackTrace;
            public string Time;
            public int Count = 1;
        }

        // Simple struct for the pending queue
        private struct PendingLog
        {
            public string Message;
            public string StackTrace;
            public LogType Type;
        }

        // ----------------------------------------------------
        // STATE VARIABLES
        // ----------------------------------------------------
        private List<LogEntry> allLogs = new List<LogEntry>();
        private List<LogEntry> collapsedLogs = new List<LogEntry>();
        private Dictionary<string, LogEntry> collapsedLookup = new Dictionary<string, LogEntry>();

        // Queue to prevents "Invalid GUILayout state" errors
        private List<PendingLog> logQueue = new List<PendingLog>();
        private readonly object queueLock = new object();

        // Layout State
        private Vector2 logListScrollPosition;
        private Vector2 stackTraceScrollPosition;
        private LogEntry selectedLog;

        // Toggles
        private bool isCollapsed = false;
        private bool showLow = true;
        private bool showMedium = true;
        private bool showHigh = true;
        private bool showCritical = true;

        // Styling
        private GUIStyle logStyleLow;
        private GUIStyle logStyleMed;
        private GUIStyle logStyleHigh;
        private GUIStyle logStyleCrit;
        private GUIStyle selectedStyle;
        private GUIStyle countBadgeStyle;
        private GUIStyle stackTraceStyle;
        private bool stylesInitialized = false;

        // Textures
        private Texture2D selectedTexture;

        // Regex for clickable stack traces
        private readonly Regex stackTraceRegex = new Regex(@"\(at (.+):(\d+)\)");

        // ----------------------------------------------------
        // UNITY LIFECYCLE
        // ----------------------------------------------------

        [MenuItem("CoreTools/Debug Console")]
        public static void ShowWindow()
        {
            var window = GetWindow<DebugConsoleWindow>("Debug Console");
            window.minSize = new Vector2(400, 300);
        }

        private void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
            if (selectedTexture != null) DestroyImmediate(selectedTexture);
        }

        /// <summary>
        /// Captures logs safely. Does NOT modify the display lists directly.
        /// </summary>
        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            lock (queueLock)
            {
                logQueue.Add(new PendingLog
                {
                    Message = logString,
                    StackTrace = stackTrace,
                    Type = type
                });
            }
            // Trigger a repaint to process the queue on the next frame
            Repaint();
        }

        /// <summary>
        /// Processes the queue. Called only once per GUI frame to ensure stability.
        /// </summary>
        private void ProcessLogQueue()
        {
            lock (queueLock)
            {
                if (logQueue.Count == 0) return;

                foreach (var pending in logQueue)
                {
                    LogFilter detectedFilter = DetermineFilter(pending.Message, pending.Type);
                    string cleanMessage = CleanMessage(pending.Message);
                    string time = System.DateTime.Now.ToString("HH:mm:ss");

                    // 1. Full History
                    LogEntry newEntry = new LogEntry
                    {
                        Message = cleanMessage,
                        Filter = detectedFilter,
                        StackTrace = pending.StackTrace,
                        Time = time
                    };
                    allLogs.Add(newEntry);

                    // 2. Collapsed Logic
                    if (collapsedLookup.TryGetValue(cleanMessage, out LogEntry existingEntry))
                    {
                        existingEntry.Count++;
                        existingEntry.Time = time;
                        existingEntry.StackTrace = pending.StackTrace;
                    }
                    else
                    {
                        LogEntry distinctEntry = new LogEntry
                        {
                            Message = cleanMessage,
                            Filter = detectedFilter,
                            StackTrace = pending.StackTrace,
                            Time = time,
                            Count = 1
                        };
                        collapsedLogs.Add(distinctEntry);
                        collapsedLookup[cleanMessage] = distinctEntry;
                    }
                }

                logQueue.Clear();
                logListScrollPosition.y = float.MaxValue; // Auto-scroll
            }
        }

        // ----------------------------------------------------
        // GUI DRAWING
        // ----------------------------------------------------

        private void OnGUI()
        {
            // 1. Process new logs BEFORE drawing anything
            ProcessLogQueue();

            // 2. Initialize Styles safely
            InitStyles();

            // 3. Draw Toolbar
            DrawToolbar();

            // 4. Split View Layout
            float totalHeight = position.height - 25; // Minus toolbar
            float logsHeight = totalHeight * 0.6f;
            float stackHeight = totalHeight * 0.4f;

            // 5. Draw Logs Area
            // We use BeginArea to keep clips tidy
            GUILayout.BeginArea(new Rect(0, 20, position.width, logsHeight));
            DrawLogList();
            GUILayout.EndArea();

            // Separator Line
            GUI.Box(new Rect(0, 20 + logsHeight, position.width, 1), "");

            // 6. Draw Stack Trace Area
            GUILayout.BeginArea(new Rect(0, 20 + logsHeight + 1, position.width, stackHeight));
            DrawStackTrace();
            GUILayout.EndArea();
        }

        private void InitStyles()
        {
            // Recreate texture if lost (happens on play/stop)
            if (selectedTexture == null)
            {
                selectedTexture = new Texture2D(1, 1);
                selectedTexture.SetPixel(0, 0, new Color(0.2f, 0.4f, 0.7f, 0.3f)); // Blue-ish selection
                selectedTexture.Apply();
            }

            if (stylesInitialized && logStyleLow != null) return;

            logStyleLow = new GUIStyle(EditorStyles.label) { richText = true };
            logStyleLow.normal.textColor = new Color(0.7f, 1f, 0.7f);

            logStyleMed = new GUIStyle(EditorStyles.label) { richText = true };
            logStyleMed.normal.textColor = new Color(1f, 1f, 0.5f);

            logStyleHigh = new GUIStyle(EditorStyles.label) { richText = true };
            logStyleHigh.normal.textColor = new Color(1f, 0.6f, 0.2f);

            logStyleCrit = new GUIStyle(EditorStyles.label) { richText = true };
            logStyleCrit.normal.textColor = new Color(1f, 0.3f, 0.3f);
            logStyleCrit.fontStyle = FontStyle.Bold;

            selectedStyle = new GUIStyle(EditorStyles.label);
            selectedStyle.normal.background = selectedTexture;
            selectedStyle.normal.textColor = Color.white;

            countBadgeStyle = new GUIStyle(EditorStyles.miniLabel);
            countBadgeStyle.alignment = TextAnchor.MiddleRight;
            countBadgeStyle.normal.textColor = Color.gray;

            stackTraceStyle = new GUIStyle(EditorStyles.miniLabel);
            stackTraceStyle.richText = true;
            stackTraceStyle.wordWrap = false;

            stylesInitialized = true;
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(50)))
            {
                lock (queueLock)
                {
                    logQueue.Clear();
                    allLogs.Clear();
                    collapsedLogs.Clear();
                    collapsedLookup.Clear();
                    selectedLog = null;
                }
            }

            GUILayout.Space(10);
            isCollapsed = GUILayout.Toggle(isCollapsed, "Collapse", EditorStyles.toolbarButton);
            GUILayout.Space(10);

            showLow = GUILayout.Toggle(showLow, "Low", EditorStyles.toolbarButton);
            showMedium = GUILayout.Toggle(showMedium, "Medium", EditorStyles.toolbarButton);
            showHigh = GUILayout.Toggle(showHigh, "High", EditorStyles.toolbarButton);
            showCritical = GUILayout.Toggle(showCritical, "Critical", EditorStyles.toolbarButton);

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawLogList()
        {
            logListScrollPosition = EditorGUILayout.BeginScrollView(logListScrollPosition);

            // Access the list reference safely
            List<LogEntry> currentList = isCollapsed ? collapsedLogs : allLogs;

            for (int i = 0; i < currentList.Count; i++)
            {
                var log = currentList[i];

                if (log.Filter == LogFilter.Low && !showLow) continue;
                if (log.Filter == LogFilter.Medium && !showMedium) continue;
                if (log.Filter == LogFilter.High && !showHigh) continue;
                if (log.Filter == LogFilter.Critical && !showCritical) continue;

                GUIStyle currentStyle = log.Filter switch
                {
                    LogFilter.Medium => logStyleMed,
                    LogFilter.High => logStyleHigh,
                    LogFilter.Critical => logStyleCrit,
                    _ => logStyleLow
                };

                Rect rowRect = EditorGUILayout.BeginHorizontal();

                // Selection Logic
                if (Event.current.type == EventType.MouseDown && rowRect.Contains(Event.current.mousePosition))
                {
                    selectedLog = log;
                    Repaint();
                }

                // Draw Selection Background
                if (selectedLog == log && selectedTexture != null)
                {
                    GUI.DrawTexture(rowRect, selectedTexture);
                }

                // Draw Text
                GUILayout.Label($"[{log.Time}]", EditorStyles.miniLabel, GUILayout.Width(60));
                GUILayout.Label(log.Message, currentStyle);

                // Draw Badge
                if (isCollapsed && log.Count > 1)
                {
                    GUILayout.Label(log.Count.ToString(), countBadgeStyle, GUILayout.Width(30));
                }
                else
                {
                    GUILayout.Space(30);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawStackTrace()
        {
            stackTraceScrollPosition = EditorGUILayout.BeginScrollView(stackTraceScrollPosition);

            if (selectedLog != null)
            {
                EditorGUILayout.LabelField("Stack Trace:", EditorStyles.boldLabel);

                string trace = selectedLog.StackTrace;
                if (!string.IsNullOrEmpty(trace))
                {
                    string[] lines = trace.Split('\n');

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        Match match = stackTraceRegex.Match(line);

                        if (match.Success)
                        {
                            // Clickable Link
                            if (GUILayout.Button(line.Trim(), stackTraceStyle))
                            {
                                string filePath = match.Groups[1].Value;
                                int lineNumber = int.Parse(match.Groups[2].Value);

                                Object asset = AssetDatabase.LoadAssetAtPath<Object>(filePath);
                                if (asset != null)
                                    AssetDatabase.OpenAsset(asset, lineNumber);
                            }
                            EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
                        }
                        else
                        {
                            // Standard Line
                            GUILayout.Label(line.Trim(), stackTraceStyle);
                        }
                    }
                }
                else
                {
                    GUILayout.Label("No stack trace available.", EditorStyles.miniLabel);
                }
            }
            else
            {
                GUILayout.Label("Select a log entry to view stack trace.", EditorStyles.miniLabel);
            }

            EditorGUILayout.EndScrollView();
        }

        // ----------------------------------------------------
        // HELPERS
        // ----------------------------------------------------

        private LogFilter DetermineFilter(string logString, LogType type)
        {
            if (logString.Contains("[FILTER:Critical]")) return LogFilter.Critical;
            if (logString.Contains("[FILTER:High]")) return LogFilter.High;
            if (logString.Contains("[FILTER:Medium]")) return LogFilter.Medium;
            if (logString.Contains("[FILTER:Low]")) return LogFilter.Low;

            return type switch
            {
                LogType.Error or LogType.Exception or LogType.Assert => LogFilter.Critical,
                LogType.Warning => LogFilter.High,
                _ => LogFilter.Low
            };
        }

        private string CleanMessage(string logString)
        {
            // Remove our internal tag so it doesn't clutter the view
            return Regex.Replace(logString, @"\[FILTER:\w+\]", "");
        }
    }
}