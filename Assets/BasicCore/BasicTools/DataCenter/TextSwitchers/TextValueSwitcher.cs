using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.Helpers.ValueSetters;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.TextSwitchers;
using BasicCore.BasicTools.ValueSetters;
using UnityEngine;

namespace BasicTools.Switchers.TextSwitchers
{
    public class TextValueSwitcher : MonoBehaviour
    {
        public static TextValueSwitcher Instance;
        public Action<DataValueTypes> OnRequestUpdate;
        private Dictionary<DataValueTypes, List<TMP_ValueSetter>> valueSetters = new Dictionary<DataValueTypes, List<TMP_ValueSetter>>();
        private Dictionary<DataValueTypes, string> pendingValues = new Dictionary<DataValueTypes, string>();
        [SerializeField] private DataCenter datacenter;
        private void Awake()
        {
            Instance = this;
            InjectorMaster.InjectorMaster.CreateDependency(this);
            datacenter.OnAnyValueChanged += UpdateValue;
        }

        private void OnDisable()
        {
            datacenter.OnAnyValueChanged -= UpdateValue;
        }

        public void RequestValueUpdate(TMP_ValueSetter valueSetter)
        {
            DataValueTypes dvt = valueSetter.GetValueType();
            if (datacenter != null)
            {
                datacenter.RefreshThisValue(dvt);
            }
            OnRequestUpdate?.Invoke(valueSetter.GetValueType());
        }
        public void RegisterValueSetter(TMP_ValueSetter setter)
        {
            DataValueTypes dataValueType = setter.GetValueType();
            
            if (!valueSetters.ContainsKey(dataValueType))
            {
                valueSetters[dataValueType] = new List<TMP_ValueSetter>();
            }
            
            // Avoid adding duplicates
            if (!valueSetters[dataValueType].Contains(setter))
            {
                valueSetters[dataValueType].Add(setter);
            }

            if (pendingValues.TryGetValue(dataValueType, out string result))
            {
                setter.SetValue(result);
                pendingValues.Remove(dataValueType);
            }
        }
        public void DeregisterValueSetter(TMP_ValueSetter setter)
        {
            DataValueTypes dataValueType = setter.GetValueType();
            
            if (valueSetters.ContainsKey(dataValueType))
            {
                valueSetters[dataValueType].Remove(setter);
            
                // Clean up empty lists
                if (valueSetters[dataValueType].Count == 0)
                {
                    valueSetters.Remove(dataValueType);
                }
            }
        }
        public void UpdateValue(DataValueTypes dataValueType, string newValue)
        {
            bool foundValue = false;
            if (valueSetters.TryGetValue(dataValueType, out var valueSetter))
            {
                foreach (var setter in valueSetter)
                {
                    foundValue = true;
                    setter.SetValue(newValue);
                }
            }
            if (!foundValue)
            {
                pendingValues.TryAdd(dataValueType, newValue);
            }
        }
    }
}
