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

        [Tooltip("Desired spacing between rope cells (in world units) when fully extended")]
        [SerializeField] private float ropeSegmentSpacing = 0.5f;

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
            ropeSegmentSpacing = Mathf.Max(0.01f, ropeSegmentSpacing);
            ropeExtrusion = Mathf.Clamp01(ropeExtrusion);
        }

        private void Start()
        {
            ropeExtrusion = 1f;
            retracted = false;
            InitializeRope();
            RenderRopes(ropeCheckPoints);
        }
        [SerializeField] private float extrusionDuration = 0.8f;
        
        private void Update()
        {
            ReadSpline();
            //renderer.RenderRope(ropeCheckPoints);
           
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
        private void LateUpdate()
        {
            RenderRopes(ropeCheckPoints);
        }

        private void ReadSpline()
        {
            if (ropeSPline == null)
            {
                ropeCheckPoints = new Vector3[0];
                return;
            }

            float length = ropeSPline.GetTotalLength();
            
            // Calculate how many cells fit on the spline based on spacing
            int segmentCount = Mathf.FloorToInt(length / ropeSegmentSpacing);
            
            // Need at least 2 points for a valid rope
            int pointCount = Mathf.Max(2, segmentCount + 1);
            
            ropeCheckPoints = ropeSPline.GetUniformPoints(pointCount);
            RenderRopes(ropeCheckPoints);
        }

        

        public void InitializeRope()
        {
            // Clear existing cells
           
            if (ropeSPline == null) return;
            // if (!TryGetComponent(out renderer))
            // {
            //     Debug.LogError($"Rope {gameObject.name} don't have renderer object");
            // }
            ReadSpline();
            
            
            RenderRopes(ropeCheckPoints);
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