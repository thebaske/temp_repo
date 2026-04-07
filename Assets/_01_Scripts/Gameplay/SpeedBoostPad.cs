using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using GameSystems.SlingShot;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedBoostPad : MonoBehaviour
    {
        [Header("Force Settings")] 
        public Vector3 localForceDirection = Vector3.forward;

        [Header("Force Gizmo Settings")] 
        public float gizmoArrowLength = 1.5f;
        public Color gizmoColor = Color.red;

        private ProjectileController _projectileController;

        private void Awake()
        {
            InjectorMaster.GetDependency<ProjectileController>(InjectController);
        }

        private void InjectController(ProjectileController obj)
        {
            _projectileController = obj;
        }

        private void OnTriggerEnter(Collider other)
        {
            HapticCaller.Instance.PlayLightHaptic();
            SoundManager.Instance.PlaySpeedPadSfx();

            var forceForward = _projectileController.GetSpeedPadForce().x;
            var duration = _projectileController.GetSpeedPadDuration();
            
            Vector3 worldDirection = transform.TransformDirection(localForceDirection.normalized);
            Vector3 forwardForce = worldDirection.normalized * forceForward;

            Projectile.Instance.LastBoostSource = BoostSourceType.JumpPad;
            Projectile.Instance.ApplyOutsideTimedForce(forwardForce, duration, ForceMode.Acceleration, true);
            Vector2 gain = _projectileController.GetSpeedPadBoostGain();
            Projectile.Instance.ApplyBoostGain(gain.x, gain.y);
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