using TMPro;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class UpgradeTextCanvas : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private TMP_Text descriptionText;

        public static UpgradeTextCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            panelHolder.SetActive(false);
        }

        public void OpenPanel()
        {
            panelHolder.SetActive(true);
        }
        
        public void ClosePanel()
        {
            panelHolder.SetActive(false);
        }

        public void ShowText(string text)
        {
            descriptionText.text = text;
        }
    }
}
