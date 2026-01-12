using Helpers.Tapables;
using UnityEngine;
using UnityEngine.InputSystem; // Required for the new Input System

/// <summary>
/// This script listens for an abstract 'Tap' Input Action and performs a raycast
/// to find and interact with objects that implement the ITappable interface.
/// 
/// Place this script on your main camera or a dedicated input manager object.
/// </summary>
public class TouchRaycaster : MonoBehaviour
{
    [Tooltip("The camera to use for raycasting. If null, will default to Camera.main.")]
    [SerializeField] private Camera _mainCamera;

    [Tooltip("The maximum distance the raycast will check for hits.")]
    [SerializeField] private float _maxRaycastDistance = 100f;

    [Tooltip("Which layers should the raycast interact with?")]
    [SerializeField] private LayerMask _tappableLayers;

    [Header("Input Actions")]
    [Tooltip("The Input Action for the 'Tap' or 'Click' action (Value type: Button).")]
    [SerializeField] private InputActionReference _tapAction;

    [Tooltip("The Input Action for the position of the tap/click (Value type: Vector2).")]
    [SerializeField] private InputActionReference _tapPositionAction;

    public static bool IsTouching;

    private void Awake()
    {
        // Fallback to the main camera if one isn't assigned
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }
    }

    private void OnEnable()
    {
        if (_tapAction == null || _tapPositionAction == null)
        {
            Debug.LogWarning($"TouchRaycaster on {gameObject.name} is missing Input Action References. Please assign them in the inspector.", this);
            return;
        }

        // Enable the actions
        _tapAction.action.Enable();
        _tapPositionAction.action.Enable();

        // Subscribe to the 'performed' event for the tap action.
        // 'Performed' is best for discrete events like a tap or click.
        _tapAction.action.performed += OnTapPerformed;
    }

    private void OnDisable()
    {
        if (_tapAction == null || _tapPositionAction == null)
        {
            return;
        }

        // Unsubscribe and disable
        _tapAction.action.performed -= OnTapPerformed;
        _tapAction.action.Disable();
        _tapPositionAction.action.Disable();
    }

    /// <summary>
    /// Called by the Input System when the '_tapAction' is performed.
    /// </summary>
    private void OnTapPerformed(InputAction.CallbackContext context)
    {
        // Read the screen position from the '_tapPositionAction'
        Vector2 screenPosition = _tapPositionAction.action.ReadValue<Vector2>();
        
        // Perform the raycast
        HandleTap(screenPosition);
    }



 

    /// <summary>
    /// Performs the raycast from the given screen position.
    /// </summary>
    /// <param name="screenPosition">The position on the screen (in pixels) to raycast from.</param>
    private void HandleTap(Vector2 screenPosition)
    {
        // Create a ray from the camera through the screen position
        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

        // Perform the raycast
        // We use Physics.Raycast for 3D. For 2D, you would use Physics2D.Raycast.
        if (Physics.Raycast(ray, out RaycastHit hit, _maxRaycastDistance, _tappableLayers))
        {
            // Check if the hit object (or any of its parents) has an ITappable component
            // Using GetComponentInParent allows for more complex prefabs
            ITappable tappableObject = hit.collider.GetComponentInParent<ITappable>();

            if (tappableObject != null && tappableObject.IsTappable())
            {
                // We found a tappable object! Call its OnTap method.
                tappableObject.OnTapped();
            }
        }
        
      
    }
}