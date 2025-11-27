using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "LongIntValue", menuName = "Values/LongIntValue")]
    public class LongIntValue : ScriptableObject
    {
        public UnityAction<ulong> MyValueChanged;
        public bool savable;
        public bool saveOnValueChange = true;
        [SerializeField] private ulong value;
        public ulong defaultValue;
        
        public ulong Value
        {
            get => value; 

            set
            {
                this.value = value;
                MyValueChanged?.Invoke(this.value);
                if (savable && saveOnValueChange)
                {
                    ES3.Save($"{name}", value);
                }
            }
        }
        
        public void AutoIncreaseByOne()
        {
            Value++;
        }

        public void AddAmount(ulong amount)
        {
            Value += amount;
        }

        public void SubtractAmount(ulong amount)
        {
            Value -= amount;
        }

        public void SaveValue()
        {
            ES3.Save($"{name}", value);
        }

        public void LoadValue()
        {
            value = ES3.Load<ulong>($"{name}", defaultValue);
        }

        [Button("Add 1K")]
        private void EditorAddAmount1()
        {
            AddAmount(1000);
        }
        
        
        [Button("Add 10K")]
        private void EditorAddAmount2()
        {
            AddAmount(10000);
        }
        
        [Button("Add 100K")]
        private void EditorAddAmount3()
        {
            AddAmount(100000);
        }
        
        [Button("Reset to default")]
        private void EditorResetToDefault()
        {
            Value = defaultValue;
        }
    }
}