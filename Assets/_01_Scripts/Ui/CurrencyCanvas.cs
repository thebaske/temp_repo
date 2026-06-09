using System;
using _01_Scripts.UI;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class CurrencyCanvas : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        public TMPValueSetter moneyValueSetter;
        public TMPValueSetter gemsValueSetter;
        public TMPValueSetter premiumGemsValueSetter;
        [SerializeField] private Transform gemsIconTransform;
        
        public static CurrencyCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        public void OpenPanel()
        {
            panelHolder.SetActive(true);
        }

        public void ClosePanel()
        {
            panelHolder.SetActive(false);
        }

        public Transform GetGemsIconTransform()
        {
            return gemsIconTransform;
        }
    }
}
