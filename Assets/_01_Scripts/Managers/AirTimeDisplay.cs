using System;
using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Gameplay.Gameplay_Settings;
using BasicTools.InjectorMaster;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Managers
{
    public class AirTimeDisplay : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI airTimeText;
        [SerializeField] private Image coinImg;

        private float _airTime;
        private bool _isDisplaying;
        private bool _isAirborne;
        private bool _canDisplay;
        private RewardSettings _rewardSettings;
        
        private Coroutine _delayCoroutine;
        
        public int TotalReward { get; private set; }

        public static AirTimeDisplay Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            FadeOut(0f);
        }

        private void Start()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _rewardSettings = provider.gameplaySettings.rewardSettings);
            
            Projectile.Instance.groundRaycaster.OnSurfaceChanged += OnSurfaceChanged;
            Projectile.Instance.OnCrashed += OnCrashed;
            
            GameManager.Instance.OnLevelWon += OnLevelWon;

            _canDisplay = true;
        }

        private void OnDestroy()
        {
            if (Projectile.Instance != null)
            {
                Projectile.Instance.groundRaycaster.OnSurfaceChanged -= OnSurfaceChanged;
                Projectile.Instance.OnCrashed -= OnCrashed;
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLevelWon -= OnLevelWon;
            }
            
            airTimeText.DOKill();
            coinImg.DOKill();
        }

        private void OnSurfaceChanged(SurfaceTypes surfaceTypes)
        {
            if (!_canDisplay) return;
            
            if (surfaceTypes == SurfaceTypes.Air)
                StartDisplay();
            else
                StopDisplay();
        }

        private void OnCrashed()
        {
            _canDisplay = false;
            StopDisplay();
        }

        private void OnLevelWon()
        {
            _canDisplay = false;
            StopDisplay();
            
            Projectile.Instance.groundRaycaster.OnSurfaceChanged -= OnSurfaceChanged;
            Projectile.Instance.OnCrashed -= OnCrashed;
            
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void Update()
        {
            if (!_isDisplaying)
                return;

            _airTime += Time.deltaTime;
            airTimeText.text = $"Air time: {_airTime * _rewardSettings.coinPerAirTime:0}";
        }

        public void StartDisplay()
        {
            _isAirborne = true;
            _isDisplaying = false;
            _airTime = 0f;

            StopDelayCoroutine();
            _delayCoroutine = StartCoroutine(DisplayAfterDelay());
        }

        public void StopDisplay()
        {
            _isAirborne = false;

            StopDelayCoroutine();

            if (_isDisplaying)
            {
                _isDisplaying = false;
                FadeOut(_rewardSettings.airTimeDisplayFadeDuration);
                TotalReward += (int)(_airTime * _rewardSettings.coinPerAirTime);
            }
        }
        
        private IEnumerator DisplayAfterDelay()
        {
            yield return new WaitForSeconds(_rewardSettings.airTimeDisplayDelay);

            if (!_isAirborne)
                yield break;

            _isDisplaying = true;
            FadeIn(_rewardSettings.airTimeDisplayFadeDuration);
        }

        private void FadeIn(float duration)
        {
            airTimeText.DOFade(1f, duration);
            coinImg.DOFade(1f, duration);
        }

        private void FadeOut(float duration)
        {
            airTimeText.DOFade(0f, duration);
            coinImg.DOFade(0f, duration);
        }

        private void StopDelayCoroutine()
        {
            if (_delayCoroutine != null)
            {
                StopCoroutine(_delayCoroutine);
                _delayCoroutine = null;
            }
        }
    }
}
