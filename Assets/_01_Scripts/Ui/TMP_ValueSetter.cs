using System;
using _01_Scripts.GameDataSystemScripts;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _01_Scripts.UI
{
    public class TMPValueSetter : MonoBehaviour
    {
        [SerializeField] private TMP_Text textToSetValue;
        [SerializeField] private RectTransform rect;
        [SerializeField] private float scale = 0.3f;

        [SerializeField] private bool subToValueSo;
        [SerializeField, ShowIf("subToValueSo")] private ScriptableObject valueSo;
        private IReadScriptableValue _value;
        
        private Vector3 _originalScale;

        private void Awake()
        {
            _value = valueSo as IReadScriptableValue;
            _originalScale = rect.localScale;
        }

        private void OnDestroy()
        {
            rect.DOKill();
        }

        private void OnEnable()
        {
            if (subToValueSo)
            {
                _value.ValueChanged += RefreshValue;
                RefreshValue();
            }
        }

        private void OnDisable()
        {
            if (subToValueSo)
                _value.ValueChanged -= RefreshValue;
        }

        private void Start()
        {
            if (subToValueSo)
            {
                RefreshValue();
            }
        }

        public void RefreshValue()
        {
            SetValue(_value.GetValueAsString());
        }
        
        private void SetValue(string value)
        {
            //add additional formatting for value
            textToSetValue.text = value;
            float localScale = _originalScale.x;
            rect.DOComplete();
            rect.DOPunchScale(new Vector3(localScale, localScale, localScale) * scale, 0.3f).OnComplete(() =>
            {
                rect.localScale = _originalScale;
            });
        }

        public void SetValueText(string value)
        {
            textToSetValue.text = value;
        }

        [Button("TestPunchScale")]
        private void TestValue()
        {
            SetValue(Random.Range(2, 100).ToString());
        }
    }
}