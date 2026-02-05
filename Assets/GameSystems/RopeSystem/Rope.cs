using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using BasicCore.Easings;
using BasicTools;
using BasicTools.BasicBezier;
using DG.Tweening;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;

namespace GameSystems.RopeSystem
{
    
    public class Rope : MonoBehaviour
    {
        public UnityAction<Rope> OnRetracted;
        [SerializeField] private EasingType easingType; 
        [Tooltip("The prefab for each rope segment. Must have RopeCell and SpringJoint components.")]
        [SerializeField] private RopeCell ropeCellPrefab;

        [SerializeField] private bool ignoreRaycast = false;
        [SerializeField] private List<RopeRenderer> renderers;
        [SerializeField] private float verticalOffset;
        [SerializeField] private BezierSpline ropeSPline;

        [Tooltip("How far the rope is extended (0 = fully retracted, 1 = fully extended)")]
        [Range(0f, 1f)]
        public float ropeExtrusion = 1f; // Public slider for editor control

        [Tooltip("Fixed number of segments along the rope (points = segments + 1)")]
        [SerializeField] private int ropeSegments = 20;

        [SerializeField] private Vector3[] ropeCheckPoints;

        public bool IsRetracted => retracted;
        [SerializeField] private float extrusionSpeed;
        private bool retracted = false;
        private List<RopeCell> _ropeCells = new List<RopeCell>();
        public List<RopeCell> GetRopeCells => _ropeCells;

        private int _previousCellCount = 0;
        private float _previousExtrusion = 1f;

        private void OnEnable()
        {
            InitializeRope();
        }

        private void OnValidate()
        {
            // Clamp values
            ropeSegments = Mathf.Max(2, ropeSegments);
            ropeExtrusion = Mathf.Clamp01(ropeExtrusion);
        }

        private void Start()
        {
            ropeExtrusion = 1f;
            retracted = false;
            InitializeRope();
        }
        [SerializeField] private float extrusionDuration = 0.8f;
        [SerializeField] private bool stopRenderRope = false;
        public void StopRope()
        {
            stopRenderRope = true;
        }
        private void Update()
        {
            if (stopRenderRope)
            {
                //gameObject.SetActive(false);
                return;
            }
            // Update every frame for moving splines (non-allocating)
            ReadSpline();
            if (ropeCheckPoints != null && ropeCheckPoints.Length >= 2)
            {
                RenderRopes(ropeCheckPoints);
            }
        }

        public void AddRopeRenderer(RopeRenderer renderer)
        {
            renderers.Add(renderer);
        }

        public void RemoveRenderer(RopeRenderer renderer)
        {
            if (renderers.Contains(renderer))
            {
                renderers.Remove(renderer);
            }
        }
        private void RenderRopes(Vector3[] checkPointsArray)
        {
            for (int i = 0; i < renderers.Count; i++)
            {
                renderers[i].RenderRope(checkPointsArray, i * verticalOffset);
            }
        }
        // private void LateUpdate()
        // {
        //     if (ropeCheckPoints != null && ropeCheckPoints.Length >= 2)
        //     {
        //         RenderRopes(ropeCheckPoints);
        //     }
        // }

        private void ReadSpline()
        {
            if (ropeSPline == null)
            {
                return;
            }

            // Fixed number of points: segments + 1
            int pointCount = ropeSegments + 1;
            
            // Allocate once, update positions every frame
            if (ropeCheckPoints == null || ropeCheckPoints.Length != pointCount)
            {
                ropeCheckPoints = new Vector3[pointCount];
            }
            
            // Fill positions uniformly along spline (0 to 1)
            for (int i = 0; i < pointCount; i++)
            {
                float t = i / (float)ropeSegments * ropeExtrusion;
                ropeCheckPoints[i] = ropeSPline.GetPoint(t);
            }
        }

        

        public void InitializeRope()
        {
            if (ropeSPline == null) return;
            
            // Pre-allocate array once
            int pointCount = ropeSegments + 1;
            if (ropeCheckPoints == null || ropeCheckPoints.Length != pointCount)
            {
                ropeCheckPoints = new Vector3[pointCount];
            }
            
            ReadSpline();
        }

      

        [SerializeField] private float spoolRadius;
        [SerializeField] private float radiusHeight;

        
        private void OnDrawGizmosSelected()
        {
            if (ropeSPline != null)
            {
                // Draw the current rope path based on extrusion
                Gizmos.color = Color.yellow;
                Vector3 prev = ropeSPline.GetPoint(0f);
                for (int i = 1; i <= 50; i++)
                {
                    float t = (float)i / 50f * ropeExtrusion;
                    Vector3 point = ropeSPline.GetPoint(t);
                    Gizmos.DrawLine(prev, point);
                    prev = point;
                }
            }

            // Draw spool
            if (spoolRadius > 0)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position + Vector3.up * radiusHeight, spoolRadius);
            }
        }

         
    }
}