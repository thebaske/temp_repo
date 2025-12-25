using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Managers
{
    public class CoinPickupDisplay : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private Image coinImg;
        [SerializeField] private float fadeDuration = 0.3f;
        [SerializeField] private float fadeOutDelay = 1f;

        private bool _isDisplaying;
        private Tween _fadeTween;

        public static CoinPickupDisplay Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            FadeOut(0f);
        }

        private void OnDestroy()
        {
            coinText.DOKill();
            coinImg.DOKill();
        }

        public void Show(int amount)
        {
            coinText.text = $"+{amount}";
            FadeIn(fadeDuration);

            DOVirtual.DelayedCall(fadeOutDelay, () => FadeOut(fadeDuration), false).SetLink(gameObject);
        }

        private void FadeIn(float duration)
        {
            coinText.DOFade(1f, duration);
            coinImg.DOFade(1f, duration);
        }

        private void FadeOut(float duration)
        {
            coinText.DOFade(0f, duration);
            coinImg.DOFade(0f, duration);
        }
    }
}
