using System;
using System.Collections.Generic;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter
{
    [CreateAssetMenu(fileName = "DataCenter", menuName = "Data/DataCenter")]
    public class DataCenter : ScriptableObject
    {
        public Action<DataValueTypes, int> OnValueChangedInt;
        public Action<DataValueTypes, float> OnValueChangedFloat;
        public Action<DataValueTypes, Vector3> OnValueChangedVector3;
        public Action<DataValueTypes, string> OnAnyValueChanged;

        public DataValue<int>[] valuesInt;
        public DataValue<float>[] valuesFloat;
        public DataValue<Vector3>[] valuesVector3;

        private Dictionary<DataValueTypes, DataValue<int>> _runtimeInts;
        private Dictionary<DataValueTypes, DataValue<float>> _runtimeFloats;
        private Dictionary<DataValueTypes, DataValue<Vector3>> _runtimeVector3s;
        
        
        
        public bool UseAsDynamicValue;

        public void Initialize()
        {
            _runtimeInts = new Dictionary<DataValueTypes, DataValue<int>>();
            _runtimeFloats = new Dictionary<DataValueTypes, DataValue<float>>();
            _runtimeVector3s = new Dictionary<DataValueTypes, DataValue<Vector3>>();

            // INT
            for (int i = 0; i < valuesInt.Length; i++)
            {
                if (PlayerPrefs.HasKey(valuesInt[i].myValueType.ToString()))
                {
                    valuesInt[i].SetValue(PlayerPrefs.GetInt(valuesInt[i].myValueType.ToString()));
                }
                _runtimeInts.TryAdd(valuesInt[i].myValueType, valuesInt[i]);
            }

            // FLOAT
            for (int i = 0; i < valuesFloat.Length; i++)
            {
                if (PlayerPrefs.HasKey(valuesFloat[i].myValueType.ToString()))
                {
                    valuesFloat[i].SetValue(PlayerPrefs.GetFloat(valuesFloat[i].myValueType.ToString()));
                }
                _runtimeFloats.TryAdd(valuesFloat[i].myValueType, valuesFloat[i]);
            }

            // VECTOR3
            for (int i = 0; i < valuesVector3.Length; i++)
            {
                var key = valuesVector3[i].myValueType.ToString();

                if (PlayerPrefs.HasKey(key + "_x"))
                {
                    var v = new Vector3(
                        PlayerPrefs.GetFloat(key + "_x"),
                        PlayerPrefs.GetFloat(key + "_y"),
                        PlayerPrefs.GetFloat(key + "_z")
                    );
                    valuesVector3[i].SetValue(v);
                }

                _runtimeVector3s.TryAdd(valuesVector3[i].myValueType, valuesVector3[i]);
            }
        }

        // ===================== GETTERS =====================
        public void Reset()
        {
            for (int i = 0; i < valuesInt.Length; i++)
            {
                valuesInt[i].ResetValue();
            }
            for (int i = 0; i < valuesFloat.Length; i++)
            {
                valuesFloat[i].ResetValue();
            }
            for (int i = 0; i < valuesVector3.Length; i++)
            {
                valuesVector3[i].ResetValue();
            }
        }
        public bool GetIntResource(DataValueTypes type, out DataValue<int> result)
        {
            if (_runtimeInts != null && _runtimeInts.TryGetValue(type, out result))
                return true;

            result = default;
            return false;
        }

        public bool GetFloatResource(DataValueTypes type, out DataValue<float> result)
        {
            if (_runtimeFloats != null && _runtimeFloats.TryGetValue(type, out result))
                return true;

            result = default;
            return false;
        }

        public bool GetVector3Resource(DataValueTypes type, out DataValue<Vector3> result)
        {
            if (_runtimeVector3s != null && _runtimeVector3s.TryGetValue(type, out result))
                return true;

            result = default;
            return false;
        }

        // ===================== SETTERS =====================

        public void SetIntResource(DataValueTypes valueType, int value)
        {
            if (_runtimeInts.TryGetValue(valueType, out var result))
            {
                result.SetValue(value);
                PlayerPrefs.SetInt(valueType.ToString(), value);
                OnValueChangedInt?.Invoke(valueType, result.Value);
                OnAnyValueChanged?.Invoke(valueType, result.Value.ToString());
            }
            else
            {
                if (UseAsDynamicValue)
                {
                    OnValueChangedInt?.Invoke(valueType, value);
                    OnAnyValueChanged?.Invoke(valueType, value.ToString());
                }
                else
                {
                    Debug.LogError($"Couldn't find value type {valueType} in DataCenter");    
                }
            }
        }

        public void RefreshThisValue(DataValueTypes dtv)
        {
            if (GetIntResource(dtv, out DataValue<int> resultint))
            {
                OnAnyValueChanged?.Invoke(dtv, resultint.Value.ToString());
            }
            if (GetFloatResource(dtv, out DataValue<float> resultfloat))
            {
                OnAnyValueChanged?.Invoke(dtv, resultfloat.Value.ToString());
            }
            if (GetVector3Resource(dtv, out DataValue<Vector3> resultVec))
            {
                OnAnyValueChanged?.Invoke(dtv, resultVec.Value.ToString());
            }
        }
        public void SetFloatResource(DataValueTypes valueType, float value)
        {
            if (_runtimeFloats.TryGetValue(valueType, out var result))
            {
                result.SetValue(value);
                PlayerPrefs.SetFloat(valueType.ToString(), value);
                OnValueChangedFloat?.Invoke(valueType, result.Value);
                OnAnyValueChanged?.Invoke(valueType, result.Value.ToString());
            }
            else
            {
                if (UseAsDynamicValue)
                {
                    OnValueChangedFloat?.Invoke(valueType, value);
                    OnAnyValueChanged?.Invoke(valueType, value.ToString());
                }
                else
                {
                    Debug.LogError($"Couldn't find value type {valueType} in DataCenter");    
                }
                
            }
        }

        public void SetVector3Resource(DataValueTypes valueType, Vector3 value)
        {
            if (_runtimeVector3s.TryGetValue(valueType, out var result))
            {
                result.SetValue(value);

                string key = valueType.ToString();
                PlayerPrefs.SetFloat(key + "_x", value.x);
                PlayerPrefs.SetFloat(key + "_y", value.y);
                PlayerPrefs.SetFloat(key + "_z", value.z);

                OnValueChangedVector3?.Invoke(valueType, result.Value);
                OnAnyValueChanged?.Invoke(valueType, result.Value.ToString());
            }
            else
            {
                if (UseAsDynamicValue)
                {
                    OnValueChangedVector3?.Invoke(valueType, value);
                    OnAnyValueChanged?.Invoke(valueType, value.ToString());
                }
                else
                {
                    Debug.LogError($"Couldn't find value type {valueType} in DataCenter");    
                }
            }
        }
    }
}
