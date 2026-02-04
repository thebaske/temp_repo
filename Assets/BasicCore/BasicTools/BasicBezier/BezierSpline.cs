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
        
        // Cached arc-length parameterization data
        private const int ARC_LENGTH_SAMPLES = 1000;
        private Vector3[] cachedSamplePoints;
        private float[] cachedDists;
        private float cachedTotalLength;
    
        private Vector3[] _lastAnchorPositions;
        
        public void OnValidate() => isDirty = true;
    
        void Update()
        {
            // Check for anchor position changes every frame (mobile-compatible)
            if (points != null && points.Count > 0)
            {
                bool changed = false;
                
                if (_lastAnchorPositions == null || _lastAnchorPositions.Length != points.Count)
                {
                    _lastAnchorPositions = new Vector3[points.Count];
                    changed = true;
                }
                
                for (int i = 0; i < points.Count; i++)
                {
                    if (points[i].anchor != null)
                    {
                        if (_lastAnchorPositions[i] != points[i].anchor.position)
                        {
                            _lastAnchorPositions[i] = points[i].anchor.position;
                            changed = true;
                        }
                    }
                }
                
                if (changed)
                {
                    isDirty = true;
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
            
            var result = new Vector3[count];
            GetUniformPointsNonAlloc(count, result);
            return result;
        }
        
        /// <summary>
        /// Non-allocating version of GetUniformPoints. Writes results into provided array.
        /// Rebuilds arc-length cache every frame for runtime compatibility with moving splines.
        /// Callers should ensure 'results' array has at least 'count' elements.
        /// </summary>
        public void GetUniformPointsNonAlloc(int count, Vector3[] results)
        {
            if (points == null || points.Count < 2 || count <= 0 || results == null)
                return;
            
            // Always rebuild at runtime for moving splines
            RebuildArcLengthCache(force: true);
            
            float total = cachedTotalLength;
            for (int i = 0; i < count; i++)
            {
                float target = (i / (float)(count - 1)) * total;
                int idx = System.Array.BinarySearch(cachedDists, target);
                if (idx < 0) idx = ~idx - 1;
                idx = Mathf.Clamp(idx, 0, ARC_LENGTH_SAMPLES - 1);
                float segLen = cachedDists[idx + 1] - cachedDists[idx];
                float lerp = segLen < 0.001f ? 0f : (target - cachedDists[idx]) / segLen;
                results[i] = Vector3.Lerp(cachedSamplePoints[idx], cachedSamplePoints[idx + 1], lerp);
            }
        }
        
        /// <summary>
        /// Gets total length using arc-length table. Rebuilds every frame at runtime.
        /// </summary>
        public float GetTotalLengthCached()
        {
            RebuildArcLengthCache(force: true);
            return cachedTotalLength;
        }
        
        private void RebuildArcLengthCache(bool force = false)
        {
            // In editor, only rebuild when dirty. At runtime, always rebuild for moving splines.
            if (!force && !Application.isPlaying && !isDirty && cachedSamplePoints != null)
                return;
            
            if (cachedSamplePoints == null)
            {
                cachedSamplePoints = new Vector3[ARC_LENGTH_SAMPLES + 1];
                cachedDists = new float[ARC_LENGTH_SAMPLES + 1];
            }
            
            cachedSamplePoints[0] = GetPoint(0f);
            cachedDists[0] = 0f;
            
            for (int i = 1; i <= ARC_LENGTH_SAMPLES; i++)
            {
                float t = i / (float)ARC_LENGTH_SAMPLES;
                cachedSamplePoints[i] = GetPoint(t);
                cachedDists[i] = cachedDists[i-1] + Vector3.Distance(cachedSamplePoints[i-1], cachedSamplePoints[i]);
            }
            
            cachedTotalLength = cachedDists[ARC_LENGTH_SAMPLES];
            isDirty = false;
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