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
        public Transform centerAnchor;     // The pocket / red part that must follow rubber midpoint
        public Projectile projectile;

        [Header("Rubber Visuals")]
        public LineRenderer leftRubber;
        public LineRenderer rightRubber;

        [Tooltip("Rubber width at the projectile / pocket area.")]
        public float rubberHalfWidth = 0.3f;

        [Tooltip("Height offset of the rubber tips above projectile position.")]
        public float rubberHeightOffset = 0.1f;

        [Header("Slingshot Settings")]
        public float limitX;
        public float limitZ;
        public float dragSensitivity;
        public float launchPower = 20f;
        public float yOffsetForLaunch = 0f;

        [Header("Camera")]
        public CinemachineVirtualCamera vcam;
        public Transform cameraFollowTarget;

        [Header("Camera Follow Settings")]
        public float yFollowSpeed = 5f;
        public float yOffset = 0f;

        // ---- Private ----
        private Camera _mainCamera;
        private Transform _projectileTrans;
        private Transform _followSource;
        private Vector3 _projectileStartPos;
        private Vector2 _pressStartPos;
        private bool _isDragging;
        private bool _isProjectileLaunched;

        // ---------------------------------------------------------
        private InputManager inputManager;

        private void Awake()
        {
            inputManager = InputManager.Instance;
        }

        private void OnEnable()
        {
            if (inputManager == null)
                inputManager = InputManager.Instance;

            if (inputManager != null)
            {
                inputManager.OnPressStart += OnPressStart;
                inputManager.OnPressEnd += OnPressEnd;
            }
        }

        private void OnDisable()
        {
            if (inputManager == null) return;

            inputManager.OnPressStart -= OnPressStart;
            inputManager.OnPressEnd -= OnPressEnd;
        }



        // ---------------------------------------------------------
        private void OnPressStart(Vector2 obj)
        {
            if (_isProjectileLaunched) return;

            _pressStartPos = Input.mousePosition;
            TryBeginDrag();
        }

        private void OnPressEnd(Vector2 obj)
        {
            if (_isDragging)
                Release();
        }

        // ---------------------------------------------------------
        private void Start()
        {
            _mainCamera = Camera.main;
            _projectileTrans = projectile.transform;
            _projectileStartPos = _projectileTrans.position;
            _followSource = _projectileTrans;

            projectile.SetToKinematic(true);

            vcam.Follow = cameraFollowTarget;
            vcam.LookAt = cameraFollowTarget;

            UpdateRubberVisuals(_projectileTrans.position);
        }

        private void Update()
        {
            if (_isDragging)
                DragProjectileXZ();
        }

        private void LateUpdate()
        {
            CamFollowerUpdate();
        }

        // ---------------------------------------------------------
        private void CamFollowerUpdate()
        {
            Vector3 pos = cameraFollowTarget.position;

            pos.x = _followSource.position.x;
            pos.z = _followSource.position.z;

            float targetY = _followSource.position.y + yOffset;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * yFollowSpeed);

            cameraFollowTarget.position = pos;
        }

        // ---------------------------------------------------------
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

        // ---------------------------------------------------------
        private void DragProjectileXZ()
        {
            Vector2 currentPos = Input.mousePosition;
            Vector2 delta = currentPos - _pressStartPos;

            float dx = (delta.x / Screen.width) * dragSensitivity;
            float dz = (delta.y / Screen.height) * dragSensitivity;

            Vector3 offset = new Vector3(dx * limitX, 0f, dz * limitZ);

            offset.x = Mathf.Clamp(offset.x, -limitX, limitX);
            offset.z = Mathf.Clamp(offset.z, -limitZ, limitZ);

            Vector3 newPos = _projectileStartPos + offset;

            newPos.y = _projectileStartPos.y;

            // Orient projectile while dragging
            Vector3 aimDir = _projectileStartPos - newPos;
            aimDir.y = 0f;

            if (aimDir.sqrMagnitude > 0.0001f)
                _projectileTrans.forward = aimDir.normalized;

            _projectileTrans.position = newPos;

            UpdateRubberVisuals(newPos);
        }

        // ---------------------------------------------------------
        private void Release()
        {
            _isDragging = false;
            _isProjectileLaunched = true;

            Vector3 dir = new Vector3(
                _projectileStartPos.x - _projectileTrans.position.x,
                yOffsetForLaunch,
                _projectileStartPos.z - _projectileTrans.position.z);

            float stretchAmount = dir.magnitude;

            projectile.LaunchProjectile(dir.normalized * stretchAmount * launchPower);

            UpdateRubberVisuals(_projectileStartPos);
        }

        // ---------------------------------------------------------
        // ⭐ NEW POCKET-FOLLOWING RUBBER SYSTEM
        // ---------------------------------------------------------
        private void UpdateRubberVisuals(Vector3 projectilePos)
        {
            if ((leftRubber == null && rightRubber == null))
                return;

            // 1) Compute base point near projectile
            Vector3 up = Vector3.up;
            Vector3 projRight = _projectileTrans.right;

            Vector3 basePos = projectilePos + up * rubberHeightOffset;

            Vector3 leftTip = basePos - projRight * rubberHalfWidth;
            Vector3 rightTip = basePos + projRight * rubberHalfWidth;

            // 2) Move pocket to midpoint (THIS FIXES YOUR ISSUE)
            if (centerAnchor != null)
            {
                centerAnchor.position = (leftTip + rightTip) * 0.5f;
            }

            // 3) Update left rubber
            if (leftRubber != null)
            {
                leftRubber.positionCount = 2;
                leftRubber.SetPosition(0, leftPalm.position);
                leftRubber.SetPosition(1, leftTip);
            }

            // 4) Update right rubber
            if (rightRubber != null)
            {
                rightRubber.positionCount = 2;
                rightRubber.SetPosition(0, rightPalm.position);
                rightRubber.SetPosition(1, rightTip);
            }
        }

        // ---------------------------------------------------------
        public void ChangeFollowSource(Transform newSource)
        {
            _followSource = newSource;
        }
    }
}