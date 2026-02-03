using System;
using System.Collections;
using Dalak.LineRenderer3D;
using UnityEngine;

namespace GameSystems.RopeSystem
{
    //[RequireComponent(typeof(LineRenderer))] 
    public class RopeRenderer : MonoBehaviour
    {
        // [Tooltip("The LineRenderer component to draw the rope.")]
        // [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private MeshRenderer mRenderer;
        [SerializeField] private LineRenderer3D lineRenderer3D;
        // No longer needs a reference to the Rope script
        [SerializeField] private Transform childrenHolder;
       
        /// <summary>
        /// Updates the LineRenderer positions to match the child transforms.
        /// Assumes LIFO (Last-In, First-Out) child order.
        /// Child 0 is the "tail" (furthest).
        /// Child [N-1] is the "head" (closest to anchor).
        /// </summary>
        public void RenderRope(Vector3[] points, float verticalOffset)
        {
            int childCount = childrenHolder.childCount;

            if (childCount == 0)
            {
                return;
            }

            lineRenderer3D.pathData.positions.Clear();
            int lineIndex = 1; // Start from 1 since 0 is the anchor
            Vector3 previousChild = Vector3.zero;
            for (int i = points.Length - 1; i > 0; i--)
            {
                
                lineRenderer3D.pathData.positions.Add(transform.InverseTransformPoint(points[i].WithAddY(verticalOffset)));
                lineIndex++;
            }
            lineRenderer3D.UpdateMesh();
        }

        public void Color(Material mRendererMaterial)
        {
            mRenderer.sharedMaterial = mRendererMaterial;
            
        }
    }
}