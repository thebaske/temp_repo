using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RetractRope))]
public class RetractRopeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RetractRope rope = (RetractRope)target;

        EditorGUILayout.Space(10);

        if (GUILayout.Button("▶ Test Retract Rope"))
        {
            if (Application.isPlaying)
            {
                rope.OnSpoolTapped();
            }
            else
            {
                Debug.LogWarning("Pokreni Play mode da testiraš uvlačenje kanapa!");
            }
        }
    }
}
