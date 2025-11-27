using System;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    public class ListenBoolValue : MonoBehaviour
    {
        [SerializeField] private BoolValue boolValue;
        [SerializeField] private bool listenOnValueChange;
        [SerializeField] private bool listenOnEnable;
        [SerializeField] private bool listenOnAwake;
        [SerializeField] private bool listenOnStart;
        public UnityEvent DoIfTrue;
        public UnityEvent DoIfFalse;
        
        private void OnEnable()
        {
            if (listenOnEnable)
            {
                if (boolValue.Value)
                    DoIfTrue?.Invoke();
                else
                    DoIfFalse?.Invoke();
            }
            
            if (listenOnValueChange)
                boolValue.MyValueChanged += BoolValueChanged;
        }

        private void OnDisable()
        {
            if (listenOnValueChange)
                boolValue.MyValueChanged -= BoolValueChanged;
        }

        private void BoolValueChanged(bool arg0)
        {
            if (boolValue.Value)
                DoIfTrue?.Invoke();
            else
                DoIfFalse?.Invoke();
        }

        private void Awake()
        {
            if (listenOnAwake)
            {
                if (boolValue.Value)
                    DoIfTrue?.Invoke();
                else
                    DoIfFalse?.Invoke();
            }
        }

        private void Start()
        {
            if (listenOnStart)
            {
                if (boolValue.Value)
                    DoIfTrue?.Invoke();
                else
                    DoIfFalse?.Invoke();
            }
        }
    }
}
