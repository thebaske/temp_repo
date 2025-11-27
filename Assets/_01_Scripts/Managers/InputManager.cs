using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _01_Scripts.Managers
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActionAsset;
        
        private InputAction _pressAction;
        private InputAction _screenPositionAction;

        public bool IsPressing { get; private set; }
        public Vector2 ScreenPosition { get; private set; }
        
        public Action<Vector2> OnPressStart;
        public Action<Vector2> OnPressEnd;
        
        public static InputManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            
            FindActions();
        }

        private void OnEnable()
        {
            _screenPositionAction.Enable();
            _pressAction.Enable();

            RegisterActions();
        }

        private void OnDisable()
        {
            _screenPositionAction.Disable();
            _pressAction.Disable();
            
            UnregisterActions();
        }

        private void FindActions()
        {
            _pressAction = inputActionAsset.FindAction("Press");
            _screenPositionAction = inputActionAsset.FindAction("ScreenPosition");
        }

        private void RegisterActions()
        {
            _pressAction.performed += PressActionOnPerformed;
            _pressAction.canceled += PressActionOnCanceled;
            
            _screenPositionAction.performed += ScreenPositionActionOnPerformed;
        }

        private void UnregisterActions()
        {
            _pressAction.performed -= PressActionOnPerformed;
            _pressAction.canceled -= PressActionOnCanceled;
            
            _screenPositionAction.performed -= ScreenPositionActionOnPerformed;
        }

        private void PressActionOnPerformed(InputAction.CallbackContext context)
        {
            IsPressing = true;
            OnPressStart?.Invoke(ScreenPosition);
        }

        private void PressActionOnCanceled(InputAction.CallbackContext context)
        {
            IsPressing = false;
            OnPressEnd?.Invoke(ScreenPosition);
        }

        private void ScreenPositionActionOnPerformed(InputAction.CallbackContext context)
        {
            ScreenPosition = context.ReadValue<Vector2>();
        }
    }
}
