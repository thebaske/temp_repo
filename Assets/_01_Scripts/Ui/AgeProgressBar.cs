using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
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

        private GameplaySettings _gameplaySettings;
        
        private void Awake()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(Callback);
        }

        private void Callback(GameplaySettingsProvider obj)
        {
            _gameplaySettings = obj.gameplaySettings;
        }

        private void Start()
        {
            progressSlider.value = DistanceTracker.Instance.BestSliderProgress;
            progressPercentText.text = $"{DistanceTracker.Instance.BestPercent}%";

            int nextLevel = LevelLoaderManager.Instance.GetNextLevelValue();

            foreach (AgeTextsData ageTextsData in _gameplaySettings.ages)
            {
                if (ageTextsData.forLevel == nextLevel)
                {
                     ageText.text = ageTextsData.ageText;
                    break;
                }
            }
        }
    }
}
