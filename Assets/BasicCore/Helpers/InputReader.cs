using System;
using UnityEngine;

namespace BasicCore.Helpers
{
    public static class InputReader
    {
        public static bool IsInputReady => InputHelper.instance != null;
        public static Vector2 InputPosition => InputHelper.instance.Position;
        public static Vector2 InputDelta => InputHelper.instance.Delta;
        
        public static event Action<InputHelper.FingerData> OnTap {
            add => InputHelper.instance.OnFingerDown += value;
            remove => InputHelper.instance.OnFingerUp -= value;
        }
        public static event Action<InputHelper.FingerData> OnMove {
            add => InputHelper.instance.OnFingerMove += value;
            remove => InputHelper.instance.OnFingerMove -= value;
        }
        public static event Action<InputHelper.FingerData> OnRelease {
            add => InputHelper.instance.OnFingerUp += value;
            remove => InputHelper.instance.OnFingerUp -= value;
        }
        
    }
}
