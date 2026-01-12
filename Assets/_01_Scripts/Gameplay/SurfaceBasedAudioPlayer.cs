using System;
using System.Collections;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SurfaceBasedAudioPlayer : MonoBehaviour
    {
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private LayerMask environmentLayer;
        [Header("Sound")]
        [SerializeField] private float fadeSpeed = 10f;
        private float waterVol;
        private float sandVol;
        private float airVol;
        private SoundManager _soundManager;
        [SerializeField] private bool initialized;
        private void Awake()
        {
            StartCoroutine(AwaitInstance());
        }
        IEnumerator AwaitInstance()
        {
            while (SoundManager.Instance is null)
            {
                yield return null;
            }
            _soundManager = SoundManager.Instance;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
            initialized = true;
        }

        private SurfaceTypes _targetSurface;
        private void UpdateVolumes()
        {
            _targetSurface = groundRaycaster.surface;
            
            float waterTarget = _targetSurface == SurfaceTypes.Water ? 1f : 0f;
            float sandTarget = _targetSurface == SurfaceTypes.Sand ? 1f : 0f;
            float airTarget = _targetSurface == SurfaceTypes.Air ? 1f : 0f;

            waterVol = Mathf.MoveTowards(waterVol, waterTarget, fadeSpeed * Time.deltaTime);
            sandVol = Mathf.MoveTowards(sandVol, sandTarget, fadeSpeed * Time.deltaTime);
            airVol = Mathf.MoveTowards(airVol, airTarget, fadeSpeed * Time.deltaTime);

            _soundManager.GetWaterSoundController().SetVolume(waterVol);
            _soundManager.GetSandSoundController().SetVolume(sandVol);
            _soundManager.GetAirborneSoundController().SetVolume(airVol);
        }
        private void LateUpdate()
        {
            if (!initialized) return;
            ReadLayerPlayAudio();
            UpdateVolumes();
        }

        private LayerMask lastPlayed;
        private void ReadLayerPlayAudio()
        {
            if (lastPlayed != groundRaycaster.CurrentLayer)
            {
                lastPlayed = groundRaycaster.CurrentLayer;
            }
            else
            {
                return;
            }
            if (groundRaycaster.surface == SurfaceTypes.Sand)
            {
                _soundManager.PlayGroundHitSfx();
            }
            if (groundRaycaster.surface == SurfaceTypes.Water)
            {
                _soundManager.PlayWaterHitSfx();
            }

            // if (groundRaycaster.surface == SurfaceTypes.Air)
            // {
            //     _soundManager.PlayGroundHitSfx();
            // }
        }
    }
}
