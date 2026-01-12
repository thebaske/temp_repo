using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BasicTools.BasicBezier
{
   

    public enum SplinePlane { XZ, XY, YZ, Free } // Added plane enum

    [ExecuteInEditMode]
    public class BezierSpline : MonoBehaviour
    {
        [Tooltip("Bezier points with anchor transforms and tangent data")]
        public List<BezierPointData> points = new List<BezierPointData>();
    
        [Tooltip("Resolution for editor preview")]
        [Range(20, 200)]
        public int editorResolution = 50;
    
        [Tooltip("Show gizmos for anchor points and tangents")]
        public bool showAnchorGizmos = true;
        
        [Tooltip("Tangents are visible and editable")]
        public bool showTangents = true;

        [Tooltip("Editing plane constraint")]
        public SplinePlane editPlane = SplinePlane.XZ; // New plane selector
    
        private float totalLength = 0f;
        public bool isDirty = true;
    
        public void OnValidate() => isDirty = true;
    
        void Update()
        {
            if (!Application.isPlaying)
            {
                bool changed = points.Any(p => p.anchor != null && p.anchor.hasChanged);
                if (changed)
                {
                    isDirty = true;
                    foreach (var p in points)
                        if (p.anchor != null) p.anchor.hasChanged = false;
                }
            }
        }
    
        void OnDrawGizmos()
        {
            if (points == null || points.Count < 2) return;
            DrawSpline();
            if (showAnchorGizmos) DrawAnchors();
        }
    
        void DrawSpline()
        {
            Gizmos.color = Color.green;
            var prev = GetPoint(0f);
            for (int i = 1; i <= editorResolution; i++)
            {
                float t = i / (float)editorResolution;
                var point = GetPoint(t);
                Gizmos.DrawLine(prev, point);
                prev = point;
            }
        }
    
        void DrawAnchors()
        {
            Gizmos.color = Color.yellow;
            foreach (var p in points)
                if (p.anchor != null) Gizmos.DrawSphere(p.anchor.position, 0.1f);
        }
    
        public Vector3 GetPoint(float t)
        {
            if (points == null || points.Count < 2)
                return Vector3.zero;
            int segments = points.Count - 1;
            if (segments == 0) return points[0].anchor.position;
            t = Mathf.Clamp01(t);
            float segmentT = t * segments;
            int index = Mathf.FloorToInt(segmentT);
            index = Mathf.Min(index, segments - 1);
            return GetBezierSegment(index, segmentT - index);
        }
    
        Vector3 GetBezierSegment(int i, float t)
        {
            var p0 = points[i].anchor.position;
            var p1 = p0 + points[i].tangentOut;
            var p2 = points[i + 1].anchor.position + points[i + 1].tangentIn;
            var p3 = points[i + 1].anchor.position;
            float u = 1f - t;
            return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
        }
    
        public Vector3[] GetUniformPoints(int count)
        {
            if (points == null || points.Count < 2 || count <= 0)
                return new Vector3[0];
            const int samples = 1000;
            var samplePoints = new Vector3[samples + 1];
            var dists = new float[samples + 1];
            samplePoints[0] = GetPoint(0f);
            dists[0] = 0f;
            for (int i = 1; i <= samples; i++)
            {
                float t = i / (float)samples;
                samplePoints[i] = GetPoint(t);
                dists[i] = dists[i-1] + Vector3.Distance(samplePoints[i-1], samplePoints[i]);
            }
            var result = new Vector3[count];
            float total = dists[samples];
            for (int i = 0; i < count; i++)
            {
                float target = (i / (float)(count - 1)) * total;
                int idx = System.Array.BinarySearch(dists, target);
                if (idx < 0) idx = ~idx - 1;
                idx = Mathf.Clamp(idx, 0, samples - 1);
                float segLen = dists[idx + 1] - dists[idx];
                float lerp = segLen < 0.001f ? 0f : (target - dists[idx]) / segLen;
                result[i] = Vector3.Lerp(samplePoints[idx], samplePoints[idx + 1], lerp);
            }
            return result;
        }
    
        public float GetTotalLength()
        {
            if (isDirty)
            {
                const int samples = 1000;
                totalLength = 0f;
                Vector3 prev = GetPoint(0f);
                for (int i = 1; i <= samples; i++)
                {
                    float t = i / (float)samples;
                    var point = GetPoint(t);
                    totalLength += Vector3.Distance(prev, point);
                    prev = point;
                }
                isDirty = false;
            }
            return totalLength;
        }

        public void AddPoint(Vector3 position)
        {
            var anchor = new GameObject($"Anchor_{points.Count}").transform;
            anchor.position = position;
            anchor.SetParent(transform);
            points.Add(new BezierPointData { anchor = anchor });
        }

        public void RemovePoint(int index)
        {
            if (index < 0 || index >= points.Count) return;
            var point = points[index];
            if (point.anchor != null) DestroyImmediate(point.anchor.gameObject);
            points.RemoveAt(index);
        }
    }
}