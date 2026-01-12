using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BasicCore.Helpers
{
    public class InputHelper : MonoBehaviour
    {
        [Serializable]
        public enum FingerSource { Touch, Mouse }

        [Serializable]
        public struct FingerData
        {
            public int fingerId;
            public FingerSource source;
            public Vector2 startPos;
            public Vector2 currentPos;
            public Vector2 delta;
            public float startTime;
            public bool isDown;

            public Vector2 SwipeVelocity => delta / Time.deltaTime;
        }

        private FingerData PrimaryFinger
        {
            get
            {
                foreach (var f in fingers.Values)
                    return f;   // return the first one found
                return default;
            }
        }

        public Vector2 Position => PrimaryFinger.currentPos;
        public Vector2 Delta => PrimaryFinger.delta;
        public bool IsTouching => fingers.Count > 0;
        
        
        public InputActionAsset inputAsset;

        private InputAction positionAction;
        private InputAction deltaAction;
        private InputAction pressAction;
        private InputAction scrollAction;

        private readonly Dictionary<int, FingerData> fingers = new Dictionary<int, FingerData>();
        public static InputHelper instance;
        public event Action<FingerData> OnFingerDown;
        public event Action<FingerData> OnFingerMove;
        public event Action<FingerData> OnFingerUp;
        public event Action<FingerData, float> OnLongPress;
        public event Action<float> OnPinch;

        private const float LONG_PRESS_TIME = 0.45f;
        

        private void Awake()
        {
            
            var player = inputAsset.FindActionMap("Player");

            positionAction = player.FindAction("Position");
            deltaAction    = player.FindAction("Delta");
            pressAction    = player.FindAction("Press");
            scrollAction   = player.FindAction("Scroll");

            player.Enable();
            instance = this;
        }

        private void Update()
        {
            ProcessMouse();
            ProcessTouches();
            DetectPinch();
            DetectLongPress();
        }

        // -----------------------------------------------------------
        // MOUSE PROCESSING
        // -----------------------------------------------------------
        private void ProcessMouse()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            bool isPressed = mouse.leftButton.isPressed;
            Vector2 pos = mouse.position.ReadValue();
            Vector2 delta = mouse.delta.ReadValue();

            if (isPressed)
            {
                if (!fingers.ContainsKey(0))
                {
                    // new press
                    fingers[0] = new FingerData
                    {
                        fingerId = 0,
                        source = FingerSource.Mouse,
                        startPos = pos,
                        currentPos = pos,
                        delta = Vector2.zero,
                        startTime = Time.time,
                        isDown = true
                    };

                    
                    OnFingerDown?.Invoke(fingers[0]);
                }
                else
                {
                    // move
                    var f = fingers[0];
                    f.delta = delta;
                    f.currentPos = pos;
                    fingers[0] = f;

                    
                    OnFingerMove?.Invoke(f);
                }
            }
            else
            {
                if (fingers.ContainsKey(0))
                {
                    var f = fingers[0];
                    f.isDown = false;

                    
                    OnFingerUp?.Invoke(f);

                    fingers.Remove(0);
                }
            }

            // Mouse wheel as pinch
            float scroll = scrollAction.ReadValue<Vector2>().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                
                OnPinch?.Invoke(scroll);
            }
        }

        // -----------------------------------------------------------
        // TOUCH PROCESSING
        // -----------------------------------------------------------
        private void ProcessTouches()
        {
            var ts = Touchscreen.current;
            if (ts == null) return;

            foreach (var touchControl in ts.touches)
            {
                int id = touchControl.touchId.ReadValue();
                bool pressed = touchControl.press.isPressed;
                Vector2 pos = touchControl.position.ReadValue();
                Vector2 delta = touchControl.delta.ReadValue();

                if (!pressed)
                {
                    if (fingers.ContainsKey(id))
                    {
                        var f = fingers[id];
                        f.isDown = false;

                        
                        OnFingerUp?.Invoke(f);

                        fingers.Remove(id);
                    }
                    continue;
                }

                if (!fingers.ContainsKey(id))
                {
                    fingers[id] = new FingerData
                    {
                        fingerId = id,
                        source = FingerSource.Touch,
                        startPos = pos,
                        currentPos = pos,
                        delta = Vector2.zero,
                        startTime = Time.time,
                        isDown = true
                    };

                    
                    OnFingerDown?.Invoke(fingers[id]);
                }
                else
                {
                    var f = fingers[id];
                    f.delta = delta;
                    f.currentPos = pos;
                    fingers[id] = f;
                    OnFingerMove?.Invoke(f);
                }
            }
        }

        // -----------------------------------------------------------
        // PINCH
        // -----------------------------------------------------------
        private void DetectPinch()
        {
            if (fingers.Count < 2) return;

            var enumerator = fingers.Values.GetEnumerator();
            enumerator.MoveNext();
            var f1 = enumerator.Current;
            enumerator.MoveNext();
            var f2 = enumerator.Current;

            float prevDist = (f1.startPos - f2.startPos).magnitude;
            float currentDist = (f1.currentPos - f2.currentPos).magnitude;
            float diff = prevDist - currentDist;

            if (Mathf.Abs(diff) > 0.5f)
                OnPinch?.Invoke(diff);
        }

        // -----------------------------------------------------------
        // LONG PRESS
        // -----------------------------------------------------------
        private void DetectLongPress()
        {
            foreach (var f in fingers.Values)
            {
                if (!f.isDown) continue;

                float elapsed = Time.time - f.startTime;
                if (elapsed > LONG_PRESS_TIME)
                    OnLongPress?.Invoke(f, elapsed);
            }
        }
    }
}
