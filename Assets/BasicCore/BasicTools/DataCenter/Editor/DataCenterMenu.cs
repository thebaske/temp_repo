using UnityEditor;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter.Editor
{
    public static class DataCenterMenu
    {
        [MenuItem("CoreTools/Clear Data", priority = 0)]
        private static void ClearData()
        {
            if (!EditorUtility.DisplayDialog(
                    "CLEAR DATA CENTER",
                    "This will RESET the DataCenter and DELETE ALL PlayerPrefs.\nThis CANNOT be undone!",
                    "Clear",
                    "Cancel"))
            {
                return;
            }

            // Find DataCenter asset
            string[] guids = AssetDatabase.FindAssets("t:DataCenter");

            if (guids.Length == 0)
            {
                Debug.LogError("❌ No DataCenter ScriptableObject found in project.");
                return;
            }

            if (guids.Length > 1)
            {
                Debug.LogWarning("⚠ Multiple DataCenter assets found. Using the first one.");
            }

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            DataCenter dataCenter = AssetDatabase.LoadAssetAtPath<DataCenter>(path);

            if (dataCenter == null)
            {
                Debug.LogError("❌ Failed to load DataCenter asset.");
                return;
            }

            // Clear PlayerPrefs
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            // Reset DataCenter
            dataCenter.Reset();
            EditorUtility.SetDirty(dataCenter);
            AssetDatabase.SaveAssets();

            Debug.Log("🔥 DataCenter cleared via menu item.");
        }
    }
}