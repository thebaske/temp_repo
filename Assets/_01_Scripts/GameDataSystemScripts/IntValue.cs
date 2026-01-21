using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "IntValue", menuName = "Values/IntValue")]
    public class IntValue : ScriptableObject
    {
        public UnityAction<int> MyValueChanged;
        public bool savable;
        public bool saveOnValueChange = true;
        [SerializeField] private int value;
        public int defaultValue;
        
        public int Value
        {
            get => value; 

            set
            {
                this.value = value;
                MyValueChanged?.Invoke(this.value);
                if (savable && saveOnValueChange)
                {
                    SaveData();
                }
            }
        }
        
        public void AutoIncreaseByOne()
        {
            Value++;
        }

        public void ResetValue()
        {
            value = defaultValue;
        }
        public void AddAmount(int amount)
        {
            Value += amount;
        }

        public void SubtractAmount(int amount)
        {
            Value -= amount;
        }

        public void SaveData()
        {
            if (savable)
                ES3.Save($"{name}", value);
        }

        public void LoadData()
        {
            value = ES3.Load($"{name}", defaultValue);
        }

        [Button]
        private void EditorAddAmount(int amount)
        {
            AddAmount(amount);
        }
        
        [Button("Reset to default")]
        private void EditorResetToDefault()
        {
            Value = defaultValue;
        }
    }
}