using UnityEngine;
using UnityEditor;

public class SaveExtrudedMesh
{
    [MenuItem("Tools/Save Selected Mesh")]
    static void SaveMesh()
    {
        GameObject obj = Selection.activeGameObject;

        if (obj == null)
        {
            Debug.LogError("No object selected!");
            return;
        }

        MeshFilter mf = obj.GetComponent<MeshFilter>();

        if (mf == null || mf.sharedMesh == null)
        {
            Debug.LogError("No mesh found!");
            return;
        }

        string path = EditorUtility.SaveFilePanelInProject(
            "Save Mesh",
            obj.name + "_Mesh",
            "asset",
            "Enter file name"
        );

        if (string.IsNullOrEmpty(path)) return;

        Mesh meshCopy = Object.Instantiate(mf.sharedMesh);
        AssetDatabase.CreateAsset(meshCopy, path);
        AssetDatabase.SaveAssets();

        Debug.Log("Mesh saved to: " + path);
    }
}