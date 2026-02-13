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
        [SerializeField] private Sprite coinSprite;
        [SerializeField] private Sprite gemSprite;
        [SerializeField] private Image currencyImg;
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
            currencyImg.DOKill();
        }

        public void ShowCoin(int amount)
        {
            coinText.text = $"+{amount}";
            currencyImg.sprite = coinSprite;
            FadeIn(fadeDuration);

            DOVirtual.DelayedCall(fadeOutDelay, () => FadeOut(fadeDuration), false).SetLink(gameObject);
        }

        public void ShowGem(int amount)
        {
            coinText.text = $"+{amount}";
            currencyImg.sprite = gemSprite;
            FadeIn(fadeDuration);

            DOVirtual.DelayedCall(fadeOutDelay, () => FadeOut(fadeDuration), false).SetLink(gameObject);
        }

        private void FadeIn(float duration)
        {
            coinText.DOFade(1f, duration);
            currencyImg.DOFade(1f, duration);
        }

        private void FadeOut(float duration)
        {
            coinText.DOFade(0f, duration);
            currencyImg.DOFade(0f, duration);
        }
    }
}
