using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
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
        [SerializeField] private List<string> ageTexts;

        private void Start()
        {
            progressSlider.value = DistanceTracker.Instance.BestSliderProgress;
            progressPercentText.text = $"{DistanceTracker.Instance.BestPercent}%";

            int ageTextIndex = LevelLoaderManager.Instance.TotalCompletedLevels;
            
            if (ageTextIndex > ageTexts.Count - 1)
                ageTextIndex = ageTexts.Count - 1;
            
            string ageTextToSet = ageTexts[ageTextIndex];
            
            ageText.text = ageTextToSet;
        }
    }
}
