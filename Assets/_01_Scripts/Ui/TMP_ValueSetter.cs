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
        [SerializeField, ShowIf("subToValueSo")] private IntValue valueSo;
        
        private Vector3 _originalScale;

        private void Awake()
        {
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
                SetValue(valueSo.Value.ToString());
                valueSo.MyValueChanged += ValueChanged;
            }
        }

        private void OnDisable()
        {
            if (subToValueSo)
                valueSo.MyValueChanged -= ValueChanged;
        }

        private void Start()
        {
            if (subToValueSo)
            {
                SetValue(valueSo.Value.ToString());
            }
        }

        private void ValueChanged(int value)
        {
            SetValue(value.ToString());
        }

        public void SetValue(string value)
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

        [Button("TestPunchScale")]
        private void TestValue()
        {
            SetValue(Random.Range(2, 100).ToString());
        }
    }
}