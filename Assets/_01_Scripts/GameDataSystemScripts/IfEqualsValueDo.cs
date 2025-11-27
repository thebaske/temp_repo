using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    public class IfEqualsValueDo : MonoBehaviour
    {
        public int valueToEqual;
        public UnityEvent DoIfMatch;
        public UnityEvent DoIfNoMatch;

        public void BoolTrue(bool value)
        {
            DoIfMatch?.Invoke();
        }

        public void BoolFalse(bool value)
        {
            DoIfMatch?.Invoke();
        }

        public void IntEqual(int otherValue)
        {
            if (valueToEqual == otherValue)
                DoIfMatch?.Invoke();
            else
                DoIfNoMatch?.Invoke();
        }
    }
}
