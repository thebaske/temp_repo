using BasicTools;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "FloatValue", menuName = "Values/FloatValue")]
    public class FloatValue : NumericValue<float>
    {
        [SerializeField] private int decimals = 2;

        public override void AddAmount(float amount)
        {
            Value += amount;
        }

        public override void SubtractAmount(float amount)
        {
            Value -= amount;
        }

        public override string GetValueAsString()
        {
            return BTools.NumberFormat(Value, 2);
        }
    }
}
