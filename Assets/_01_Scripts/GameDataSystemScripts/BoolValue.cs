using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "BoolValue", menuName = "Values/BoolValue")]
    public class BoolValue : ScriptableObject
    {
        public UnityAction<bool> MyValueChanged;
        public bool savable;
        public bool saveOnValueChange = true;
        [SerializeField] private bool value;
        public bool defaultValue;
        public bool Value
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
        
        public void SaveData()
        {
            if (savable)
                ES3.Save($"{name}", value);
        }

        public void LoadData()
        {
            if (!savable)
                value = defaultValue;
            else
                value = ES3.Load($"{name}", defaultValue);
        }

        [Button]
        public void SetOpposite() => Value = !Value;
    } 
}
