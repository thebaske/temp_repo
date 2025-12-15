using System;
using System.Collections;
using DG.Tweening;
using MoreMountains.Tools;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class BackgroundMusicController : MonoBehaviour
    {
        [SerializeField] private float musicLowerToPercent;
        
        private AudioSource _musicAudioSource;
        private float _currentMusicVolume;

        private bool _isLowered;

        // Start is called before the first frame update
        private IEnumerator Start()
        {
            // Give it some time so music starts first on start
            yield return new WaitForSeconds(1f);
            
            _musicAudioSource = MMSoundManager.Instance.FindByID(100);
            _currentMusicVolume = _musicAudioSource.volume;
        }

        public void LowerMusicVolume()
        {
            FadeVolume(_currentMusicVolume * (musicLowerToPercent / 100f), 1f);
            _isLowered = true;
        }

        public void RestoreMusicVolume()
        {
            if (_musicAudioSource != null)
            {
                if (!_isLowered) return;
                
                FadeVolume(_currentMusicVolume, 1f);
                _isLowered = false;
            }
        }
        
        public void FadeVolume(float targetVolume, float duration)
        {
            // Kills any existing volume tween on this AudioSource
            DOTween.Kill(_musicAudioSource);

            DOTween.To(() => _musicAudioSource.volume,
                    x => _musicAudioSource.volume = x,
                    targetVolume,
                    duration)
                .SetEase(Ease.Linear);
        }
    }
}
