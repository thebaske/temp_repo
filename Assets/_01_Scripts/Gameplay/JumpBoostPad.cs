using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DataSystem;
using GameSystems.SlingShot;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class JumpBoostPad : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameEvent jumpPadUsedEvent;
        
        [Header("Force Settings")] 
        public Vector3 localForceDirection = Vector3.forward;
        public bool applyForwardForce;
        public bool applyUpwardForce;

        [Header("Force Gizmo Settings")] 
        public float gizmoArrowLength = 1.5f;
        public Color gizmoColor = Color.red;

        [Header("Animation Settings")] 
        [SerializeField] private Renderer targetRenderer;

        [SerializeField] private Color defaultColor = Color.black;
        [SerializeField] private Color activeColor = Color.green;

        [SerializeField] private float fadeTime;
        [SerializeField] private float holdTime;
        [SerializeField] private float loopDelay;

        private readonly int[] _arrowMaterialIndices = { 1, 2, 3 };
        private Material[] _mats;

        private void Awake()
        {
            if (targetRenderer != null)
            {
                _mats = targetRenderer.materials;

                foreach (int i in _arrowMaterialIndices)
                    _mats[i].color = defaultColor;

                targetRenderer.materials = _mats;
            }
            InjectorMaster.GetDependency<ProjectileController>(InjectController);
        }

        private void InjectController(ProjectileController obj)
        {
            pControler = obj;
        }

        protected ProjectileController pControler;
        private void Start()
        {
            if (targetRenderer != null)
                StartCoroutine(ArrowLoop());
        }

        private IEnumerator ArrowLoop()
        {
            while (true)
            {
                for (int i = 0; i < _arrowMaterialIndices.Length; i++)
                {
                    int matIndex = _arrowMaterialIndices[i];
                    yield return AnimateColor(_mats[matIndex], defaultColor, activeColor, fadeTime);
                    yield return new WaitForSeconds(holdTime);
                    yield return AnimateColor(_mats[matIndex], activeColor, defaultColor, fadeTime);
                }

                yield return new WaitForSeconds(loopDelay);
            }
        }

        private IEnumerator AnimateColor(Material mat, Color from, Color to, float time)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / time;
                mat.color = Color.Lerp(from, to, t);
                yield return null;
            }
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            HapticCaller.Instance.PlayLightHaptic();
            SoundManager.Instance.PlaySpeedPadSfx();

            float forceForward = 1;
            float forceUpward = 1f;
            
            float duration = 2;
            if (pControler != null)
            {
                forceForward = pControler.GetJumpPadForce().x;
                forceUpward = pControler.GetJumpPadForce().y;
                duration = pControler.GetJumpPadDuration();
            }
            Vector3 worldDirection = transform.TransformDirection(localForceDirection.normalized);
            Vector3 forwardForce = worldDirection.normalized * forceForward;
            Vector3 upwardFOrce = Vector3.up * forceUpward;

            Vector3 totalForce = Vector3.zero;
            
            if (applyForwardForce)
                totalForce += forwardForce;
            
            if (applyUpwardForce)
                totalForce += upwardFOrce;
            
            Projectile.Instance.LastBoostSource = BoostSourceType.JumpPad;
            Projectile.Instance.ApplyOutsideTimedForce(totalForce, duration, ForceMode.Acceleration, true);
            Vector2 gain = pControler.GetJumpPadBoostGain();
            Projectile.Instance.ApplyBoostGain(gain.x, gain.y);
            
            jumpPadUsedEvent.RaiseInt(1);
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