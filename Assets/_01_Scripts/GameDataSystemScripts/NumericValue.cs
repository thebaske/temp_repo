using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    public abstract class NumericValue<T> : ScriptableObject, IReadScriptableValue
    {
        public UnityAction<T> MyValueChanged;
        public event Action ValueChanged;

        public bool savable;
        public bool saveOnValueChange = true;

        [SerializeField] protected T value;
        public T defaultValue;

        public virtual T Value
        {
            get => value;
            set
            {
                this.value = value;
                MyValueChanged?.Invoke(this.value);
                ValueChanged?.Invoke();
                if (savable && saveOnValueChange)
                    SaveData();
            }
        }

        public virtual void ResetValue()
        {
            Value = defaultValue;
        }

        public abstract void AddAmount(T amount);

        public abstract void SubtractAmount(T amount);

        [Button]
        private void EditorAddAmount(T amount)
        {
            AddAmount(amount);
        }

        [Button("Reset to default")]
        private void EditorResetToDefault()
        {
            ResetValue();
        }

        public virtual void SaveData()
        {
            if (savable)
                ES3.Save(name, Value);
        }

        public virtual void LoadData()
        {
            Value = ES3.Load(name, defaultValue);
        }

        public virtual string GetValueAsString()
        {
            return ToString();
        }
    }
}