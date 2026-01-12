using UnityEditor;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter.Editor
{
    [CustomEditor(typeof(DataCenter))]
    public class DataCenter_Editor : UnityEditor.Editor
    {
        private DataCenter dataCenter;

        private DataValueTypes selectedType;

        private void OnEnable()
        {
            dataCenter = (DataCenter)target;
            selectedType = 0;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("DATA CENTER CONTROLS", EditorStyles.boldLabel);

            // ==============================
            // SAVE ALL
            // ==============================
            if (GUILayout.Button("Save ALL Values"))
            {
                SaveAll();
            }

            EditorGUILayout.Space(10);

            // ==============================
            // SINGLE VALUE SAVE
            // ==============================
            EditorGUILayout.LabelField("Save Single Value", EditorStyles.boldLabel);

            selectedType = (DataValueTypes)EditorGUILayout.EnumPopup("Value Type", selectedType);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Save INT"))
            {
                SaveSingleInt(selectedType);
            }

            if (GUILayout.Button("Save FLOAT"))
            {
                SaveSingleFloat(selectedType);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            // ==============================
            // RESET
            // ==============================
            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("RESET ALL SAVED VALUES"))
            {
                if (EditorUtility.DisplayDialog(
                        "RESET DATA CENTER",
                        "This will delete ALL saved PlayerPrefs values.\nThis CANNOT be undone!",
                        "Reset",
                        "Cancel"))
                {
                    ResetAll();
                }
            }
            GUI.backgroundColor = Color.white;
        }

        // ==============================
        // SAVE ALL
        // ==============================
        private void SaveAll()
        {
            if (dataCenter.valuesInt != null)
            {
                foreach (var val in dataCenter.valuesInt)
                {
                    PlayerPrefs.SetInt(val.myValueType.ToString(), val.Value);
                }
            }

            if (dataCenter.valuesFloat != null)
            {
                foreach (var val in dataCenter.valuesFloat)
                {
                    PlayerPrefs.SetFloat(val.myValueType.ToString(), val.Value);
                }
            }

            PlayerPrefs.Save();
            Debug.Log("✅ DataCenter: All values saved.");
        }

        // ==============================
        // SAVE SINGLE INT
        // ==============================
        private void SaveSingleInt(DataValueTypes type)
        {
            if (dataCenter.valuesInt == null) return;

            foreach (var val in dataCenter.valuesInt)
            {
                if (val.myValueType == type)
                {
                    PlayerPrefs.SetInt(type.ToString(), val.Value);
                    PlayerPrefs.Save();
                    Debug.Log($"✅ INT Saved: {type} = {val.Value}");
                    return;
                }
            }

            Debug.LogWarning($"❌ No INT value found for {type}");
        }

        // ==============================
        // SAVE SINGLE FLOAT
        // ==============================
        private void SaveSingleFloat(DataValueTypes type)
        {
            if (dataCenter.valuesFloat == null) return;

            foreach (var val in dataCenter.valuesFloat)
            {
                if (val.myValueType == type)
                {
                    PlayerPrefs.SetFloat(type.ToString(), val.Value);
                    PlayerPrefs.Save();
                    Debug.Log($"✅ FLOAT Saved: {type} = {val.Value}");
                    return;
                }
            }

            Debug.LogWarning($"❌ No FLOAT value found for {type}");
        }

        // ==============================
        // RESET ALL
        // ==============================
        private void ResetAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            dataCenter.Reset();
            Debug.Log("🔥 DataCenter: All PlayerPrefs cleared.");
        }
    }
}
