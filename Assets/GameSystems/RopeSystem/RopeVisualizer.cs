
using System;
using GameSystems.SlingShot;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameSystems.RopeSystem
{
    public class RopeVisualizer : MonoBehaviour
    {   
        
        [SerializeField] private RopeRenderer ropeRenderer;
        [SerializeField] private Transform[] ropeWayPoints;
        [SerializeField] private SlingShotAnchor leftAnchor, rightAnchor;
        [SerializeField] private Transform launchPoint;
        
        private void FixedUpdate()
        {
            PositionTheRope();
        }
        [Button("PositionTheRope")]
        void PositionTheRope()
        {
            ropeWayPoints[2].position = leftAnchor.AttachmentPoint.position;
            ropeWayPoints[0].position = rightAnchor.AttachmentPoint.position;
            ropeWayPoints[1].position = launchPoint.position;
        }
    }
}
