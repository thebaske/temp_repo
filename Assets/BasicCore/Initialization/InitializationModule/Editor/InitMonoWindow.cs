using System.Collections.Generic;
using System.IO;
using System.Linq;
using BasicCore.Initialization.InitializationModule;
using Unity.Plastic.Newtonsoft.Json;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;
[System.Serializable]
public class InitOrderEntry { public string globalId; public int orderId; }
[System.Serializable]
public class InitOrderMap { public string scene; public List<InitOrderEntry> entries = new List<InitOrderEntry>(); }


namespace BasicCore.InjectModule.InitiMaster.Editor
{
    public class InitMonoWindow : EditorWindow
    {
        private List<InitMono> initMonos = new List<InitMono>();
        private ReorderableList reorderableList;
        private InitOrderMap orderMap;
        private string sceneName;

        private string GetMapDirectory() => Application.dataPath + "/Resources/InitMono/";
        private string GetMapPath(string scene) => Path.Combine(GetMapDirectory(), $"InitOrder_{scene}.json");

        private string GetGlobalIdString(Object obj)
        {
            GlobalObjectId id;
            id = GlobalObjectId.GetGlobalObjectIdSlow(obj);
            return id.ToString();
        }

        private InitOrderMap LoadMapForScene(string scene)
        {
            var resPath = $"InitMono/InitOrder_{scene}";
            TextAsset ta = Resources.Load<TextAsset>(resPath);
            if (ta == null) return new InitOrderMap { scene = scene };
            try { return JsonConvert.DeserializeObject<InitOrderMap>(ta.text) ?? new InitOrderMap { scene = scene }; }
            catch { return new InitOrderMap { scene = scene }; }
        }

        private void SaveMapForScene()
        {
            string dir = GetMapDirectory();
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = GetMapPath(sceneName);
            string json = JsonConvert.SerializeObject(orderMap, Formatting.Indented);
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
        }
        private void RecalculateFromCurrentOrder()
        {
            // Assigned first (>=0), then unassigned (-1) as they appear
            int nextId = 0;
            for (int i = 0; i < initMonos.Count; i++)
            {
                var m = initMonos[i];
                if (m == null) continue;
                // Give every item a contiguous id in current order
                if (m.OrderId != nextId)
                {
                    Undo.RecordObject(m, "Recalculate InitMono IDs");
                    m.SetOrderId(nextId);
                    EditorUtility.SetDirty(m);
                }
                // Update map
                var gid = GetGlobalIdString(m);
                if (!string.IsNullOrEmpty(gid))
                {
                    var entry = orderMap.entries.FirstOrDefault(e => e.globalId == gid);
                    if (entry == null) orderMap.entries.Add(new InitOrderEntry { globalId = gid, orderId = nextId });
                    else entry.orderId = nextId;
                }
                nextId++;
            }
            SaveMapForScene();
        }

        private void BuildMapFromScene()
        {
            orderMap = new InitOrderMap { scene = sceneName, entries = new List<InitOrderEntry>() };
            var all = Resources.FindObjectsOfTypeAll<InitMono>();
            foreach (var m in all)
            {
                if (m == null) continue;
                var go = m.gameObject;
                if (EditorUtility.IsPersistent(go)) continue; // skip assets/prefabs
                if (!go.scene.IsValid()) continue;            // ensure it's a scene object
                var gid = GetGlobalIdString(m);
                if (string.IsNullOrEmpty(gid)) continue;
                orderMap.entries.Add(new InitOrderEntry { globalId = gid, orderId = m.OrderId });
            }
        }


        private Initializer initializer;
        private Vector2 scrollPosition; // Scroll position for the scroll view

        [MenuItem("Initialization/InitMono Manager")]
        public static void ShowWindow()
        {
            GetWindow<InitMonoWindow>("InitMono Manager");
        }

        private void OnEnable()
        {
            sceneName = SceneManager.GetActiveScene().name;
            orderMap = LoadMapForScene(sceneName);
            if (orderMap.entries == null || orderMap.entries.Count == 0)
            {
                // First-time setup: build mapping from existing scene OrderIds and save it
                BuildMapFromScene();
                SaveMapForScene();
            }
            RefreshInitMonos();
            SetupReorderableList();
        }



        private void OnGUI()
        {
            // Title
            GUILayout.Label("InitMono Manager", EditorStyles.boldLabel);

            // Show play mode warning
            if (Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Read-only mode during play. OrderIds cannot be modified while playing.", MessageType.Info);
            }

            // Refresh Button
            if (GUILayout.Button("Refresh InitMonos"))
            {
                RefreshInitMonos();
                SetupReorderableList();
            }
            // Recalculate button: assign contiguous IDs 0..N-1 by current visible order and persist
            // Disable during play mode
            GUI.enabled = !Application.isPlaying;
            if (GUILayout.Button("Recalculate IDs from Current Order"))
            {
                RecalculateFromCurrentOrder();
                RefreshInitMonos();
                SetupReorderableList();
            }
            GUI.enabled = true;


            // Start Scroll View
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Width(position.width), GUILayout.Height(position.height - 50));

            // Draw the ReorderableList
            if (reorderableList != null)
            {
                reorderableList.DoLayoutList();
            }

            // End Scroll View
            EditorGUILayout.EndScrollView();
        }

        private void RefreshInitMonos()
        {
            // Rebuild the list from the scene (including inactive), but DO NOT change IDs automatically.
            initMonos.Clear();

            var all = Resources.FindObjectsOfTypeAll<InitMono>();
            foreach (var m in all)
            {
                if (m == null) continue;
                var go = m.gameObject;
                if (EditorUtility.IsPersistent(go)) continue; // skip assets/prefabs
                if (!go.scene.IsValid()) continue;            // ensure it's a scene object
                initMonos.Add(m);
            }

            // Only apply mapping and modify OrderIds when NOT in play mode
            // During play mode, just display current state without modifications
            if (!Application.isPlaying)
            {
                // Apply mapping: set OrderId from JSON for known components, set -1 for unknown
                var mapDict = orderMap?.entries?.ToDictionary(e => e.globalId, e => e.orderId) ?? new Dictionary<string, int>();
                foreach (var m in initMonos)
                {
                    var gid = GetGlobalIdString(m);
                    if (gid != null && mapDict.TryGetValue(gid, out var savedOrder))
                    {
                        if (m.OrderId != savedOrder)
                        {
                            Undo.RecordObject(m, "Apply Init Order from Map");
                            m.SetOrderId(savedOrder);
                            EditorUtility.SetDirty(m);
                        }
                    }
                    else
                    {
                        if (m.OrderId != -1)
                        {
                            Undo.RecordObject(m, "Mark InitMono Unassigned");
                            m.SetOrderId(-1);
                            EditorUtility.SetDirty(m);
                        }
                    }
                }
            }

            // Sort by OrderId but keep -1 at the end (unassigned)
            initMonos.Sort((a, b) =>
            {
                int ao = a.OrderId; int bo = b.OrderId;
                if (ao == bo) return 0;
                if (ao < 0) return 1; // a is unassigned -> after b
                if (bo < 0) return -1; // b is unassigned -> after a
                return ao.CompareTo(bo);
            });

            // Update initializer's expected count (only assigned count) - but only when not in play mode
            if (!Application.isPlaying)
            {
                int assignedCount = 0; foreach (var m in initMonos) { if (m.OrderId >= 0) assignedCount++; }
                initializer = FindObjectOfType<Initializer>();
                if (initializer != null)
                {
                    initializer.SetMaxCount(assignedCount);
                }
            }
        }

        private void SetupReorderableList()
        {
            // Initialize the ReorderableList with the initMonos list
            // Disable reordering during play mode
            bool canReorder = !Application.isPlaying;
            reorderableList = new ReorderableList(initMonos, typeof(InitMono), canReorder, true, false, false);

            reorderableList.drawHeaderCallback = (Rect rect) =>
            {
                EditorGUI.LabelField(rect, "InitMono Objects (List Order = ID)");
            };

            reorderableList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
            {
                if (index < initMonos.Count)
                {
                    InitMono initMono = initMonos[index];

                    if (initMono == null) return;

                    // Draw object label (mark unassigned clearly)
                    float objectLabelWidth = rect.width * 0.5f;
                    string label = (initMono.OrderId >= 0)
                        ? $"{initMono.GetType().Name} (ID: {initMono.OrderId})"
                        : $"{initMono.GetType().Name} (UNASSIGNED)";
                    EditorGUI.LabelField(new Rect(rect.x, rect.y, objectLabelWidth, EditorGUIUtility.singleLineHeight), label);

                    // show read-only ID / status
                    float idFieldWidth = rect.width * 0.2f;
                    string idLabel = (initMono.OrderId >= 0) ? $"ID: {initMono.OrderId}" : "ID: -1";
                    EditorGUI.LabelField(new Rect(rect.x + objectLabelWidth + 10, rect.y, idFieldWidth, EditorGUIUtility.singleLineHeight), idLabel);

                    // Draw a button to select the object in the scene
                    float buttonWidth = rect.width * 0.2f;

                    // compute button color by status: current = red, initialized = green, pending = blue, unassigned = gray
                    Color oldBg = GUI.backgroundColor;
                    Color statusColor = (initMono.OrderId < 0) ? Color.gray : Color.blue;
                    if (initMono.OrderId >= 0 && initMono.IsInitialized)
                    {
                        statusColor = Color.green;
                    }
                    else if (initMono.OrderId >= 0 && initializer != null && initMono.OrderId == initializer.GetProgress)
                    {
                        statusColor = Color.red;
                    }
                    GUI.backgroundColor = statusColor;

                    if (GUI.Button(new Rect(rect.x + objectLabelWidth + idFieldWidth + 20, rect.y, buttonWidth, EditorGUIUtility.singleLineHeight), "Select"))
                    {
                        Selection.activeGameObject = initMono.gameObject;
                    }
                    GUI.backgroundColor = oldBg;
                }
            };


            reorderableList.onReorderCallback = (ReorderableList list) =>
            {
                // Only allow reordering when not in play mode
                if (Application.isPlaying) return;

                // Recompute contiguous IDs only for the assigned block (OrderId >= 0); keep unassigned (-1) at the end
                var assigned = initMonos.Where(m => m != null && m.OrderId >= 0).ToList();
                var unassigned = initMonos.Where(m => m != null && m.OrderId < 0).ToList();

                // Write new contiguous IDs to assigned
                for (int i = 0; i < assigned.Count; i++)
                {
                    var mono = assigned[i];
                    if (mono.OrderId != i)
                    {
                        Undo.RecordObject(mono, "Reorder InitMono");
                        mono.SetOrderId(i);
                        EditorUtility.SetDirty(mono);
                    }
                    // update map entry
                    var gid = GetGlobalIdString(mono);
                    if (!string.IsNullOrEmpty(gid))
                    {
                        var entry = orderMap.entries.FirstOrDefault(e => e.globalId == gid);
                        if (entry == null) { orderMap.entries.Add(new InitOrderEntry { globalId = gid, orderId = i }); }
                        else { entry.orderId = i; }
                    }
                }

                // Persist mapping
                SaveMapForScene();

                // Update initializer max count to assigned count
                initializer = FindObjectOfType<Initializer>();
                if (initializer != null)
                {
                    initializer.SetMaxCount(assigned.Count);
                }
            };

            reorderableList.elementHeight = EditorGUIUtility.singleLineHeight + 4;
        }
    }
}
