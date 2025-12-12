using System;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class GameEndCanvas : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        
        public static GameEndCanvas Instance { get; private set; }
        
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
    }
}
