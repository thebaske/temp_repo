using System;
using _01_Scripts.Gameplay;
using BasicTools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameSystems.SlingShot
{
    public class TrackPull : MonoBehaviour
    {
        [SerializeField] private Vector2 pullrangeUI;
        [SerializeField] private Image fillImage;
        [SerializeField] private SlingshotController manager;
        [SerializeField] private TMP_Text percentageText;
        [SerializeField] private GameObject dragHand;
        private bool onboardShown;
        private void Update()
        {
            fillImage.fillAmount = BTools.RemapValues(0f, 1f, pullrangeUI.x, pullrangeUI.y, manager.PullCapacity);
            percentageText.text = (manager.PullCapacity * 100).ToString("f0") + "%";
            if (fillImage.fillAmount <= pullrangeUI.x && !onboardShown)
            {
                dragHand.SetActive(true);
            }
            else
            {
                onboardShown = true;
                dragHand.SetActive(false);
            }
        }
    }
}
