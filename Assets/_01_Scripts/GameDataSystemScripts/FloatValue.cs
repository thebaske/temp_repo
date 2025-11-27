using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [Serializable]
    [CreateAssetMenu(fileName = "FloatValue", menuName = "Values/FloatValue")]
    public class FloatValue : ScriptableObject
    {
        public UnityAction<float> MyValueChanged;
        public bool savable;
        public bool saveOnValueChange = true;
        [SerializeField] private float value;
        public float defaultValue;
        
        public float Value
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
        
        public void AddAmount(float amount)
        {
            Value += amount;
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
        private void EditorAddAmount(float amount)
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
