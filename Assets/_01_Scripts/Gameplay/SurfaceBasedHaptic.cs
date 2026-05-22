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
        
        private GameplaySettings.GeneralGameplaySettings _generalGameplaySettings;
        private HapticCaller.RapidHapticHandle _sandContactRapidHapticHandle;
        
        private void Start()
        {
            Projectile.Instance.OnCrashed += OnCrashed;
            groundRaycaster.OnSurfaceChanged += OnSurfaceChanged;
            
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectGameplaySettings);
        }

        private void InjectGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            _generalGameplaySettings = gameplaySettingsProvider.gameplaySettings.generalGameplaySettings;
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
            _sandContactRapidHapticHandle = HapticCaller.Instance.PlayRapidHaptic(HapticCaller.HapticType.Light,
                _generalGameplaySettings.sandHapticPlayInterval);
        }
        
        private void HandleSandExit()
        {
            HapticCaller.Instance.StopRapidHaptic(_sandContactRapidHapticHandle);
            _sandContactRapidHapticHandle = null;
        }
    }
}
