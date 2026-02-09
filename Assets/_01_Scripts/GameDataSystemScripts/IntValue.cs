using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "IntValue", menuName = "Values/IntValue")]
    public class IntValue : NumericValue<int>
    {
        public void AutoIncreaseByOne()
        {
            Value++;
        }

        public override void AddAmount(int amount)
        {
            Value += amount;
        }

        public override void SubtractAmount(int amount)
        {
            Value -= amount;
        }

        public override string GetValueAsString()
        {
            return BTools.NumberFormat(Value, Value < 1000 ? 0 : 1);
        }
    }
}