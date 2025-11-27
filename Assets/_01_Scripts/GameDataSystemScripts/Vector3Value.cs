using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "Vector3Value", menuName = "Values/Vector3Value")]
    public class Vector3Value : ScriptableObject
    {
        public UnityAction<Vector3> MyValueChanged;
        public bool savable;
        public bool saveOnValueChange = true;
        [SerializeField] private Vector3 value;
        public Vector3 defaultValue;
        
        public Vector3 Value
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

        public void AddAmount(Vector3 amount)
        {
            Value += amount;
        }

        public void SubtractAmount(Vector3 amount)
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
        private void EditorAddAmount(Vector3 amount)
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