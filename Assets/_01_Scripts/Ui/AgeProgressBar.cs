using System;
using _01_Scripts.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Ui
{
    public class AgeProgressBar : MonoBehaviour
    {
        [SerializeField] private Slider progressSlider;
        [SerializeField] private TMP_Text progressPercentText;
        [SerializeField] private TMP_Text ageText;

        private void Start()
        {
            progressSlider.value = DistanceTracker.Instance.BestSliderProgress;
            progressPercentText.text = $"{DistanceTracker.Instance.BestPercent}%";
        }
    }
}
