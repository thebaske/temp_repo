using UnityEngine;
using UnityEngine.EventSystems;

namespace GameSystems.OnScreenJoystick
{
    using UnityEngine;
using UnityEngine.EventSystems;

public class OnScreenFloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Settings")]
    [SerializeField] private float maxRadius = 100f;
    [SerializeField] private float fadeSpeed = 10f; 
    [Tooltip("Multiplies input. Higher value = less drag distance needed to reach max speed.")]
    [SerializeField] private float sensitivity = 1f;

    [Header("References")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform knob;
    [SerializeField] private CanvasGroup canvasGroup;

    // Raw input set by drag/release events
    private static Vector2 _rawJoystickValue;

    /// <summary>
    /// Multiplier (0..1) applied to upward joystick input (Y &lt; 0 = nose up).
    /// Set by gameplay systems — e.g. the flight height ceiling — to dampen pitch-up
    /// input when the player approaches the ceiling. Both physics (predictor) and
    /// visuals (SteerLean) read JoystickValue, so they stay in sync automatically.
    /// 1 = no damping (default), 0 = upward input fully blocked.
    /// </summary>
    public static float UpwardInputDamper { get; set; } = 1f;

    /// <summary>
    /// Effective joystick value, with UpwardInputDamper applied to upward (Y &lt; 0) component.
    /// Downward (dive) input is never dampened.
    /// </summary>
    public static Vector2 JoystickValue
    {
        get
        {
            Vector2 v = _rawJoystickValue;
            if (v.y < 0f) v.y *= UpwardInputDamper;
            return v;
        }
        private set => _rawJoystickValue = value;
    }

    private Vector2 _inputVector;
    private float _targetAlpha;

    private void Start()
    {
        _targetAlpha = 0f;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
        JoystickValue = Vector2.zero;
    }

    private void Update()
    {
        if (canvasGroup != null && Mathf.Abs(canvasGroup.alpha - _targetAlpha) > 0.01f)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, _targetAlpha, Time.deltaTime * fadeSpeed);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _targetAlpha = 1f;

        RectTransform container = transform as RectTransform;
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            container, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 localPoint))
        {
            background.anchoredPosition = localPoint;
        }

        knob.anchoredPosition = Vector2.zero;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 localPoint))
        {
            // Calculate the vector from the center of the background to the touch point
            Vector2 positionDifference = localPoint;

            // --- Visual Knob Clamping ---
            if (positionDifference.magnitude > maxRadius)
            {
                positionDifference = positionDifference.normalized * maxRadius;
            }
            knob.anchoredPosition = positionDifference;

            // --- Normalized Input Calculation (-1 to 1) ---
            // Divide by maxRadius to get a 0-1 range, then apply sensitivity
            Vector2 input = (positionDifference / maxRadius) * sensitivity;

            // Clamp the magnitude to 1 so diagonal movement isn't "faster" than cardinal movement
            if (input.magnitude > 1f)
            {
                input = input.normalized;
            }

            // Update both local and global static values
            _inputVector = input;
            JoystickValue = input;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _targetAlpha = 0f;
        _inputVector = Vector2.zero;
        JoystickValue = Vector2.zero; // Reset static value on release
        knob.anchoredPosition = Vector2.zero;
    }
}
}