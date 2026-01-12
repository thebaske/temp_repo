using System;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter
{
    [System.Serializable]
    public class DataValue<T>
    {
        public Action<DataValueTypes, T> OnMyValueChanged;
        public DataValueTypes myValueType;
        public T Value;
        public T defaultValue;
        public virtual void SetValue(T invalue)
        {
            Value = invalue;
            OnMyValueChanged?.Invoke(myValueType, Value);
        }

        public virtual T GetValue()
        {
            return Value;
        }

        public void ResetValue()
        {
            Value = defaultValue;
        }
        public DataValueTypes GetValueType => myValueType;
    }
}
