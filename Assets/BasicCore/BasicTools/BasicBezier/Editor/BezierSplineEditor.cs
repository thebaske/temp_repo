using UnityEditor;
using UnityEngine;
using System.Linq;

namespace BasicTools.BasicBezier.Editor
{
    [CustomEditor(typeof(BezierSpline))]
    public class BezierSplineEditor : UnityEditor.Editor
    {
        private int pointCount = 50;
        private GameObject previewHolder;

        // Helper: Constrain position to selected plane
        Vector3 ConstrainToPlane(Vector3 newPos, Vector3 refPos, SplinePlane plane)
        {
            switch (plane)
            {
                case SplinePlane.XZ: return new Vector3(newPos.x, refPos.y, newPos.z);
                case SplinePlane.XY: return new Vector3(newPos.x, newPos.y, refPos.z);
                case SplinePlane.YZ: return new Vector3(refPos.x, newPos.y, newPos.z);
                default: return newPos; // Free
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
        
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Uniform Sampling", EditorStyles.boldLabel);
            pointCount = EditorGUILayout.IntSlider("Point Count", pointCount, 2, 200);
        
            var spline = (BezierSpline)target;
        
            if (GUILayout.Button("Generate Preview Points"))
                GeneratePreview(spline);
        
            if (GUILayout.Button("Clear Preview") && previewHolder != null)
            {
                DestroyImmediate(previewHolder);
                previewHolder = null;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Point Management", EditorStyles.boldLabel);
            
            if (GUILayout.Button("Add Point at End"))
            {
                Vector3 pos = spline.points.Count > 0 ? 
                    spline.points.Last().anchor.position + Vector3.forward * 5f : 
                    spline.transform.position;
                spline.AddPoint(pos);
                EditorUtility.SetDirty(target);
            }

            if (spline.points.Count > 2)
            {
                if (GUILayout.Button("Remove Last Point"))
                {
                    spline.RemovePoint(spline.points.Count - 1);
                    EditorUtility.SetDirty(target);
                }
            }
        
            EditorGUILayout.LabelField($"Total Length: {spline.GetTotalLength():F2} units");
        }
    
        void OnSceneGUI()
        {
            var spline = (BezierSpline)target;
            if (spline.points == null || spline.points.Count < 2) return;

            // Draw and edit anchors + tangents
            for (int i = 0; i < spline.points.Count; i++)
            {
                var point = spline.points[i];
                if (point.anchor == null) continue;

                // Anchor handle with plane constraint
                EditorGUI.BeginChangeCheck();
                var newPos = Handles.PositionHandle(point.anchor.position, Tools.pivotRotation == PivotRotation.Local ? 
                    point.anchor.rotation : Quaternion.identity);
                
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(point.anchor, "Move Anchor");
                    // Apply plane constraint
                    point.anchor.position = ConstrainToPlane(newPos, point.anchor.position, spline.editPlane);
                    spline.OnValidate();
                }

                // Tangent handles with plane constraint
                if (spline.showTangents)
                {
                    DrawTangentHandle(spline, i, true);
                    DrawTangentHandle(spline, i, false);
                }
            }

            // Draw spline
            Handles.color = Color.yellow;
            var prev = spline.GetPoint(0f);
            for (int i = 1; i <= spline.editorResolution; i++)
            {
                float t = i / (float)spline.editorResolution;
                var point = spline.GetPoint(t);
                Handles.DrawLine(prev, point);
                prev = point;
            }
        }

        void DrawTangentHandle(BezierSpline spline, int pointIndex, bool isOutTangent)
        {
            var point = spline.points[pointIndex];
            Vector3 anchorPos = point.anchor.position;
            Vector3 handlePos = anchorPos + (isOutTangent ? point.tangentOut : point.tangentIn);
            
            EditorGUI.BeginChangeCheck();
            
            float size = HandleUtility.GetHandleSize(handlePos) * 0.1f;
            var fmh_121_70_638985459268981746 = Quaternion.identity; Vector3 newHandlePos = Handles.FreeMoveHandle(handlePos, size, Vector3.zero, Handles.CubeHandleCap);
            
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(spline, "Move Tangent");
                
                // Apply plane constraint to handle
                Vector3 constrainedHandlePos = ConstrainToPlane(newHandlePos, anchorPos, spline.editPlane);
                Vector3 newTangent = constrainedHandlePos - anchorPos;
                
                if (isOutTangent)
                    point.tangentOut = newTangent;
                else
                    point.tangentIn = newTangent;

                // Handle constraints (Aligned/Mirrored)
                if (point.handleType != BezierPointData.HandleType.Free)
                {
                    Vector3 oppositeTangent = isOutTangent ? point.tangentIn : point.tangentOut;
                    Vector3 newOpposite = Vector3.zero;
                    
                    if (point.handleType == BezierPointData.HandleType.Mirrored)
                    {
                        newOpposite = -newTangent;
                    }
                    else if (point.handleType == BezierPointData.HandleType.Aligned)
                    {
                        float oppositeLen = oppositeTangent.magnitude;
                        Vector3 direction = -newTangent.normalized;
                        newOpposite = direction * oppositeLen;
                    }

                    if (isOutTangent)
                        point.tangentIn = newOpposite;
                    else
                        point.tangentOut = newOpposite;
                }

                EditorUtility.SetDirty(spline);
                spline.OnValidate();
            }

            // Visual feedback
            Handles.color = Color.cyan * 0.5f;
            Handles.DrawLine(anchorPos, handlePos);
            Handles.color = Color.cyan;
            Handles.SphereHandleCap(0, handlePos, Quaternion.identity, size * 0.8f, EventType.Repaint);
        }
    
        void GeneratePreview(BezierSpline spline)
        {
            if (previewHolder != null) DestroyImmediate(previewHolder);
        
            previewHolder = new GameObject($"Preview_{spline.gameObject.name}");
            previewHolder.transform.SetParent(spline.transform);
            previewHolder.hideFlags = HideFlags.DontSave;
        
            var points = spline.GetUniformPoints(pointCount);
            foreach (var pos in points)
            {
                var go = new GameObject("p");
                go.transform.SetParent(previewHolder.transform);
                go.transform.position = pos;
                go.hideFlags = HideFlags.DontSave;
                go.AddComponent<PointGizmo>();
            }
        }
    
        void OnDisable()
        {
            if (previewHolder != null) DestroyImmediate(previewHolder);
        }
    }

    public class PointGizmo : MonoBehaviour
    {
        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, 0.05f);
        }
    }
}