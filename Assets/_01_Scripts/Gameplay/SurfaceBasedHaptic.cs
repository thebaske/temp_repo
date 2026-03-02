using System;
using System.Collections;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SurfaceBasedHaptics : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GroundRaycaster groundRaycaster;
        
        private GameplaySettings.GeneralDelaysAndIntervals _generalDelaysAndIntervals;
        private Coroutine _sandHapticCoroutine;
        
        private void Start()
        {
            Projectile.Instance.OnCrashed += OnCrashed;
            groundRaycaster.OnSurfaceChanged += OnSurfaceChanged;
            
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectGameplaySettings);
        }

        private void InjectGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            _generalDelaysAndIntervals = gameplaySettingsProvider.gameplaySettings.generalDelaysAndIntervals;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashed -= OnCrashed;
            groundRaycaster.OnSurfaceChanged -= OnSurfaceChanged;
        }

        private void OnCrashed()
        {
            groundRaycaster.OnSurfaceChanged -= OnSurfaceChanged;
            HandleSandExit();
        }

        private void OnSurfaceChanged(SurfaceTypes surfaceType)
        {
            if (surfaceType == SurfaceTypes.Water)
            {
                HandleWaterEnter();
                HandleSandExit();
            }
            else if (surfaceType == SurfaceTypes.Sand)
            {
                HandleSandEnter();
                HandleWaterExit();
            }
            else
            {
                HandleWaterExit();
                HandleSandExit();
            }
        }

        private void HandleWaterEnter()
        {
        }

        private void HandleWaterExit()
        {
        }

        private void HandleSandEnter()
        {
            _sandHapticCoroutine = StartCoroutine(HapticFeedbackRoutine());
        }
        
        private void HandleSandExit()
        {
            if (_sandHapticCoroutine != null)
                StopCoroutine(_sandHapticCoroutine);
        }
        
        private IEnumerator HapticFeedbackRoutine()
        {
            while (true)
            {
                HapticCaller.Instance.PlayLightHaptic();
                yield return new WaitForSeconds(_generalDelaysAndIntervals.sandHapticPlayInterval);
            }
        }
    }
}
