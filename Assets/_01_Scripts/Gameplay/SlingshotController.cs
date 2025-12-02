using System;
using _01_Scripts.Managers;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SlingshotController : MonoBehaviour
    {
        [Header("References")]
        public Transform leftPalm;
        public Transform rightPalm;
        public Projectile projectile;

        [Header("Rubber Visuals")]
        public LineRenderer leftRubber;
        public LineRenderer rightRubber;

        [Header("Slingshot Settings")]
        public float limitX;
        public float limitZ;
        public float dragSensitivity; // lower = slower movement
        public float launchPower = 20f;
        public float yOffsetForLaunch;

        [Header("Camera")]
        public CinemachineVirtualCamera vcam;
        public Transform cameraFollowTarget; // Proxy object that cinemachine follows

        [Header("Camera Follow Settings")]
        public float yFollowSpeed = 5f; // Smooth Y-axis follow speed
        public float yOffset = 0f;      // Offset above projectile/ragdoll

        // ----- Private -----
        private Camera _mainCamera;
        private Transform _projectileTrans;
        private Transform _followSource;
        private Vector3 _projectileStartPos;
        private Vector2 _pressStartPos;
        private bool _isDragging;
        private bool _isProjectileLaunched;

        private void OnEnable()
        {
            InputManager.Instance.OnPressStart += OnPressStart;
            InputManager.Instance.OnPressEnd += OnPressEnd;
        }

        private void OnDisable()
        {
            InputManager.Instance.OnPressStart -= OnPressStart;
            InputManager.Instance.OnPressEnd -= OnPressEnd;
        }

        private void OnPressStart(Vector2 obj)
        {
            if (_isProjectileLaunched) return;
            _pressStartPos = Input.mousePosition;
            TryBeginDrag();
        }

        private void OnPressEnd(Vector2 obj)
        {
            if (_isDragging) Release();
        }

        private void Start()
        {
            _mainCamera = Camera.main;
            _projectileTrans = projectile.transform;
            _projectileStartPos = _projectileTrans.position;
            _followSource = _projectileTrans;

            projectile.SetToKinematic(true);

            // Set Cinemachine to follow the proxy
            vcam.Follow = cameraFollowTarget;
            vcam.LookAt = cameraFollowTarget;

            UpdateRubberVisuals(_projectileTrans.position);
        }

        private void Update()
        {
            if (_isDragging) DragProjectileXZ();
        }

        private void LateUpdate()
        {
            CamFollowerUpdate();
        }

        private void CamFollowerUpdate()
        {
            Vector3 pos = cameraFollowTarget.position;

            // ALWAYS follow X and Z
            pos.x = _followSource.position.x;
            pos.z = _followSource.position.z;

            // ALWAYS follow Y smoothly (projectile AND ragdoll)
            float targetY = _followSource.position.y + yOffset;
            pos.y = Mathf.Lerp(
                pos.y,
                targetY,
                Time.deltaTime * yFollowSpeed
            );

            // Apply final camera follow target position
            cameraFollowTarget.position = pos;
        }

        private void TryBeginDrag()
        {
            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                if (hit.rigidbody == projectile.GetRigidbody())
                {
                    _isDragging = true;
                    projectile.SetToKinematic(true);
                }
            }
        }

        private void DragProjectileXZ()
        {
            Vector2 currentPos = Input.mousePosition;
            Vector2 delta = currentPos - _pressStartPos;

            // Convert screen delta to normalized values
            float dx = (delta.x / Screen.width) * dragSensitivity;
            float dz = (delta.y / Screen.height) * dragSensitivity;

            // Create offset from drag
            Vector3 offset = new Vector3(dx * limitX, 0f, dz * limitZ);

            // Clamp per axis
            offset.x = Mathf.Clamp(offset.x, -limitX, limitX);
            offset.z = Mathf.Clamp(offset.z, -limitZ, limitZ);

            // Apply to starting position
            Vector3 newPos = _projectileStartPos + offset;

            // Lock Y axis
            newPos.y = _projectileStartPos.y;

            // *** NEW: orient projectile towards launch direction while dragging ***
            // Launch direction is from pulled position back to start position.
            Vector3 aimDir = _projectileStartPos - newPos;   // where it will fly when released
            aimDir.y = 0f;                                   // keep it flat on XZ

            if (aimDir.sqrMagnitude > 0.0001f)
            {
                _projectileTrans.forward = aimDir.normalized;
            }
            // *** END NEW ***

            _projectileTrans.position = newPos;

            UpdateRubberVisuals(newPos);
        }

        private void Release()
        {
            _isDragging = false;
            _isProjectileLaunched = true;

            // Direction to launch (XZ only)
            Vector3 dir = new Vector3(
                _projectileStartPos.x - _projectileTrans.position.x,
                yOffsetForLaunch,
                _projectileStartPos.z - _projectileTrans.position.z
            );

            float stretchAmount = dir.magnitude;

            projectile.LaunchProjectile(dir.normalized * stretchAmount * launchPower);

            // Reset rubber visuals
            UpdateRubberVisuals(_projectileStartPos);
        }

        private void UpdateRubberVisuals(Vector3 projectilePos)
        {
            if (leftRubber != null)
            {
                leftRubber.positionCount = 2;
                leftRubber.SetPosition(0, leftPalm.position);
                leftRubber.SetPosition(1, projectilePos);
            }

            if (rightRubber != null)
            {
                rightRubber.positionCount = 2;
                rightRubber.SetPosition(0, rightPalm.position);
                rightRubber.SetPosition(1, projectilePos);
            }
        }

        public void ChangeFollowSource(Transform newSource)
        {
            _followSource = newSource;
        }
    }
}