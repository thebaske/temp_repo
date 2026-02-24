using System;
using System.Collections;
using _01_Scripts.Managers;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SurfaceBasedAudioPlayer : MonoBehaviour
    {
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private LayerMask environmentLayer;
        
        [Header("Sound")]
        [SerializeField] private float fadeSpeed = 10f;
        private float _waterVol;
        private float _sandVol;
        private float _airVol;
        private SurfaceTypes _targetSurface;
        private LayerMask _lastPlayed;
        private SoundManager _soundManager;
        private Projectile _projectile;
        private bool _shouldUpdateVolume;
        
        [ShowInInspector, ReadOnly] private bool _initialized;
        
        private void Awake()
        {
            StartCoroutine(AwaitInstance());
        }

        private IEnumerator AwaitInstance()
        {
            while (SoundManager.Instance is null)
            {
                yield return null;
            }
            
            _soundManager = SoundManager.Instance;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
            _initialized = true;
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
            _projectile.OnLaunched += OnLaunched;
            
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            _projectile.OnLaunched -= OnLaunched;
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnLaunched()
        {
            DOVirtual.DelayedCall(1f, () => _shouldUpdateVolume = true, false);
        }

        private void OnCrashed()
        {
            _shouldUpdateVolume = false;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
        }

        private void OnLevelWon()
        {
            _shouldUpdateVolume = false;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
        }

        private void UpdateVolumes()
        {
            _targetSurface = groundRaycaster.Surface;
            
            float waterTarget = _targetSurface == SurfaceTypes.Water ? 1f : 0f;
            float sandTarget = _targetSurface == SurfaceTypes.Sand ? 1f : 0f;
            float airTarget = _targetSurface == SurfaceTypes.Air ? 1f : 0f;

            _waterVol = Mathf.MoveTowards(_waterVol, waterTarget, fadeSpeed * Time.deltaTime);
            _sandVol = Mathf.MoveTowards(_sandVol, sandTarget, fadeSpeed * Time.deltaTime);
            _airVol = Mathf.MoveTowards(_airVol, airTarget, fadeSpeed * Time.deltaTime);

            _soundManager.GetWaterSoundController().SetVolume(_waterVol);
            _soundManager.GetSandSoundController().SetVolume(_sandVol);
            _soundManager.GetAirborneSoundController().SetVolume(_airVol);
        }
        private void LateUpdate()
        {
            if (!_shouldUpdateVolume) return;
            ReadLayerPlayAudio();
            UpdateVolumes();
        }

        private void ReadLayerPlayAudio()
        {
            if (_lastPlayed != groundRaycaster.CurrentLayer)
            {
                _lastPlayed = groundRaycaster.CurrentLayer;
            }
            else
            {
                return;
            }
            if (groundRaycaster.Surface == SurfaceTypes.Sand)
            {
                _soundManager.PlayGroundHitSfx();
            }
            if (groundRaycaster.Surface == SurfaceTypes.Water)
            {
                _soundManager.PlayWaterHitSfx();
            }
        }
    }
}
