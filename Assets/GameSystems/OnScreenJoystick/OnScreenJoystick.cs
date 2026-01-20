using UnityEngine;
using UnityEngine.EventSystems;

namespace GameSystems.OnScreenJoystick
{
    public class OnScreenFloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Settings")]
        [SerializeField] private float maxRadius = 100f;
        [SerializeField] private float fadeSpeed = 10f; // How fast it fades in/out
        [Tooltip("Multiplies input. Higher value = less drag distance needed to reach max speed.")]
        [SerializeField] private float sensitivity = 1f; 

        [Header("References")]
        [SerializeField] private RectTransform background; // The visual circle background
        [SerializeField] private RectTransform knob;       // The visual knob
        [SerializeField] private CanvasGroup canvasGroup;  // Attached to the Background object

        private Vector2 _inputVector;
        private float _targetAlpha; // Internal variable to track desired visibility

        // Public property to read the joystick value
        public Vector2 Direction => _inputVector;

        private void Start()
        {
            // Initialize: Start hidden (alpha 0)
            _targetAlpha = 0f;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }

        private void Update()
        {
            // Smoothly move the alpha towards the target value
            if (canvasGroup != null && Mathf.Abs(canvasGroup.alpha - _targetAlpha) > 0.01f)
            {
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, _targetAlpha, Time.deltaTime * fadeSpeed);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // 1. Set target alpha to 1 (Visible)
            _targetAlpha = 1f;

            // 2. Move the background to the touch point
            RectTransform container = transform as RectTransform;
            
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                container, 
                eventData.position, 
                eventData.pressEventCamera, 
                out Vector2 localPoint))
            {
                background.anchoredPosition = localPoint;
            }

            // 3. Reset Knob to center
            knob.anchoredPosition = Vector2.zero;
            
            // 4. Immediately trigger drag to calculate input if the touch wasn't perfectly centered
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
                Vector2 positionDifference = localPoint;

                // --- Visual Calculation (Knob) ---
                // We always clamp the visual knob to the maxRadius so it stays inside the UI
                if (positionDifference.magnitude > maxRadius)
                {
                    positionDifference = positionDifference.normalized * maxRadius;
                }
                knob.anchoredPosition = positionDifference;

                // --- Input Calculation (Output) ---
                // 1. Calculate raw normalized value (0 to 1 based on radius)
                Vector2 rawInput = positionDifference / maxRadius;

                // 2. Apply Sensitivity
                Vector2 sensitiveInput = rawInput * sensitivity;

                // 3. Clamp output to magnitude 1. 
                // This ensures that even with high sensitivity, the output vector never exceeds length 1.
                if (sensitiveInput.magnitude > 1f)
                {
                    sensitiveInput = sensitiveInput.normalized;
                }

                _inputVector = sensitiveInput;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // 1. Set target alpha to 0 (Invisible)
            _targetAlpha = 0f;

            // 2. Reset values
            _inputVector = Vector2.zero;
            knob.anchoredPosition = Vector2.zero;
        }
    }
}