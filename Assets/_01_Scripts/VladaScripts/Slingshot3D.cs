using UnityEngine;
using Cinemachine;

public class Slingshot3D : MonoBehaviour
{
    [Header("References")]
    public Transform leftPalm;
    public Transform rightPalm;
    public Transform slingshotCenter;

    public Transform projectile;            // The launched object
    public Rigidbody projectileRb;          // Rigidbody on projectile
    public Camera mainCamera;

    [Header("Rubber Visuals")]
    public LineRenderer leftRubber;
    public LineRenderer rightRubber;

    [Header("Slingshot Settings")]
    public float maxStretch = 10f;
    public float launchPower = 20f;

    [Header("Camera")]
    public CinemachineVirtualCamera vcam;
    public Transform cameraFollowTarget;    // Proxy object that cinemachine follows

    [Header("Camera Follow Settings")]
    public float yFollowSpeed = 5f;   // Smooth Y-axis follow speed
    public float yOffset = 0f;        // Offset above projectile/ragdoll

    // Internal camera switching: projectile → ragdoll
    private bool followRagdoll = false;
    private Transform ragdollFollowTarget;

    private bool _isDragging;
    private Vector3 _initialProjectilePos;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (projectileRb == null && projectile != null)
            projectileRb = projectile.GetComponent<Rigidbody>();

        _initialProjectilePos = projectile.position;
        projectileRb.isKinematic = true;

        // Set Cinemachine to follow the proxy
        if (vcam != null && cameraFollowTarget != null)
        {
            vcam.Follow = cameraFollowTarget;
            vcam.LookAt = cameraFollowTarget;
        }

        UpdateRubberVisuals(projectile.position);
    }

    private void Update()
    {
        HandleInput();
    }

    private void LateUpdate()
    {
        if (cameraFollowTarget == null)
            return;

        // Select follow source: projectile by default, ragdoll after impact
        Transform source = followRagdoll && ragdollFollowTarget != null
            ? ragdollFollowTarget
            : projectile;

        if (source == null)
            return;

        Vector3 pos = cameraFollowTarget.position;

        // ALWAYS follow X and Z
        pos.x = source.position.x;
        pos.z = source.position.z;

        // NEW: ALWAYS follow Y smoothly (projectile AND ragdoll)
        float targetY = source.position.y + yOffset;
        pos.y = Mathf.Lerp(
            pos.y,
            targetY,
            Time.deltaTime * yFollowSpeed
        );

        // Apply final camera follow target position
        cameraFollowTarget.position = pos;

        // Optional: keep rotation locked
        // cameraFollowTarget.rotation = Quaternion.identity;
    }

    // Called by RagdollActivator once projectile collides with surface
    public void StartFollowingRagdoll(Transform ragdollRoot)
    {
        ragdollFollowTarget = ragdollRoot;
        followRagdoll = true;
    }

    // ---------------- INPUT & SLINGSHOT LOGIC ----------------

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryBeginDrag();
        }

        if (_isDragging)
        {
            DragProjectileXZ();
        }

        if (Input.GetMouseButtonUp(0) && _isDragging)
        {
            Release();
        }
    }

    private void TryBeginDrag()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            if (hit.rigidbody == projectileRb)
            {
                _isDragging = true;
                projectileRb.isKinematic = true;
            }
        }
    }

    /// <summary>
    /// Drag projectile only on XZ plane.
    /// </summary>
    private void DragProjectileXZ()
    {
        Plane dragPlane = new Plane(Vector3.up, slingshotCenter.position);
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (dragPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);

            hitPoint.y = slingshotCenter.position.y;   // keep Y fixed here

            Vector3 offset = hitPoint - slingshotCenter.position;
            offset = Vector3.ClampMagnitude(offset, maxStretch);

            Vector3 newPos = slingshotCenter.position + offset;
            newPos.y = slingshotCenter.position.y;

            projectile.position = newPos;

            UpdateRubberVisuals(newPos);
        }
    }

    private void Release()
    {
        _isDragging = false;

        projectileRb.isKinematic = false;

        // Direction to launch (XZ only)
        Vector3 dir = new Vector3(
            slingshotCenter.position.x - projectile.position.x,
            0f,
            slingshotCenter.position.z - projectile.position.z
        );

        float stretchAmount = dir.magnitude;

        projectileRb.velocity = Vector3.zero;
        projectileRb.angularVelocity = Vector3.zero;

        if (stretchAmount > 0.001f)
        {
            projectileRb.AddForce(
                dir.normalized * stretchAmount * launchPower,
                ForceMode.Impulse
            );
        }

        // Reset rubber visuals
        UpdateRubberVisuals(slingshotCenter.position);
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

    // Optional reset
    public void ResetProjectile()
    {
        followRagdoll = false;
        ragdollFollowTarget = null;

        projectileRb.isKinematic = true;
        projectileRb.velocity = Vector3.zero;
        projectileRb.angularVelocity = Vector3.zero;

        projectile.position = _initialProjectilePos;
        UpdateRubberVisuals(projectile.position);
    }
}