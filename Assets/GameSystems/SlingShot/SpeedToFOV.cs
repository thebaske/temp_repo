using System;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameSystems.SlingShot
{
    public class SpeedToFOV : MonoBehaviour
    {
        [SerializeField] private CinemachineVirtualCamera cmv_FlyCam;
        [SerializeField] private Projectile _rb;
        [SerializeField] private Vector2 minMaxFov;
        [SerializeField] private float boostFovChangeSpeed;
        [SerializeField] private float unBoostFovChangeSpeed;
        private void Update()
        {
            if (_rb.IsBoosting)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, minMaxFov.y, boostFovChangeSpeed * Time.deltaTime);
            }
            else if (cmv_FlyCam.m_Lens.FieldOfView > minMaxFov.x)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, minMaxFov.x, unBoostFovChangeSpeed * Time.deltaTime);
            }
            
        }
    }
}
