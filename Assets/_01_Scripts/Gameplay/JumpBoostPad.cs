using System;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class JumpBoostPad : MonoBehaviour
    {
        [Header("Settings")]
        public Vector3 localForceDirection = Vector3.forward;
        public float forceStrength = 10f;
        
        [Header("Gizmo Settings")]
        public float gizmoArrowLength = 1.5f;
        public Color gizmoColor = Color.red;
        
        private void OnTriggerEnter(Collider other)
        {
            HapticCaller.Instance.PlayLightHaptic();
            
            Vector3 worldDirection = transform.TransformDirection(localForceDirection.normalized);
            Projectile.Instance.ApplyOutsideForce(worldDirection * forceStrength);
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;

            Vector3 origin = transform.position;
            Vector3 direction = transform.TransformDirection(localForceDirection.normalized);

            Gizmos.DrawLine(origin, origin + direction * gizmoArrowLength);
            DrawArrowHead(origin + direction * gizmoArrowLength, direction);
        }

        private void DrawArrowHead(Vector3 position, Vector3 direction)
        {
            float headLength = gizmoArrowLength * 0.25f;
            float headAngle = 25f;

            Vector3 right = Quaternion.LookRotation(direction) *
                            Quaternion.Euler(0, 180 + headAngle, 0) *
                            Vector3.forward;

            Vector3 left = Quaternion.LookRotation(direction) *
                           Quaternion.Euler(0, 180 - headAngle, 0) *
                           Vector3.forward;

            Gizmos.DrawLine(position, position + right * headLength);
            Gizmos.DrawLine(position, position + left * headLength);
        }
    }
}
