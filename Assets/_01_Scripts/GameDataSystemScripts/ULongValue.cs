using BasicTools;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "ULongValue", menuName = "Values/ULongValue")]
    public class ULongValue : NumericValue<ulong>
    {
        public override void AddAmount(ulong amount)
        {
            Value += amount;
        }

        public override void SubtractAmount(ulong amount)
        {
            Value -= amount;
        }
        
        public override string GetValueAsString()
        {
            return BTools.NumberFormat(Value, Value < 1000 ? 0 : 1);
        }
    }
}