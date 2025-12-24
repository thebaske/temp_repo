using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class GameEndCanvas : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private TMP_Text rewardTxt;
        [SerializeField] private float coinFillUpDuration;
        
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

        public void SetRewardText(int rewardAmount)
        {
            int currentValue = 0;
            
            DOTween.To(
                () => currentValue,
                x =>
                {
                    currentValue = x;
                    rewardTxt.text = currentValue.ToString();
                },
                rewardAmount,
                coinFillUpDuration
            );
        }
    }
}
