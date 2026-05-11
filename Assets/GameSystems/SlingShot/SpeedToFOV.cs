using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using Cinemachine;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class SpeedToFOV : MonoBehaviour
    {
        [SerializeField] private CinemachineVirtualCamera cmv_FlyCam;

        private Projectile _projectile;
        private GameplaySettings.GeneralGameplaySettings _generalGameplaySettings;
        
        private Vector2 _minMaxFov;
        private float _boostFovChangeSpeed;
        private float _unBoostFovChangeSpeed;
        [SerializeField] private float sandFOV;
        private void Start()
        {
            InjectorMaster.GetDependency<Projectile>(projectile => _projectile = projectile);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _generalGameplaySettings = provider.gameplaySettings.generalGameplaySettings);
            _minMaxFov = _generalGameplaySettings.speedFovMinMaxFov;
            _boostFovChangeSpeed = _generalGameplaySettings.speedFovBoostChangeSpeed;
            _unBoostFovChangeSpeed = _generalGameplaySettings.speedFovUnBoostChangeSpeed;
        }

        private void Update()
        {
            if (_projectile.groundRaycaster.Surface == SurfaceTypes.Sand)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, sandFOV, _unBoostFovChangeSpeed * Time.deltaTime);
                return;
            }
            if (_projectile.IsBoosting)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, _minMaxFov.y, _boostFovChangeSpeed * Time.deltaTime);
            }
            else if (!Mathf.Approximately(cmv_FlyCam.m_Lens.FieldOfView, _minMaxFov.x))
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, _minMaxFov.x, _unBoostFovChangeSpeed * Time.deltaTime);
            }

            
            
        }
    }
}
