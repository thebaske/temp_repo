using System;
using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using Cinemachine;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class SpeedToFOV : MonoBehaviour
    {
        [SerializeField] private CinemachineVirtualCamera cmv_FlyCam;
        [SerializeField] private Projectile _rb;
        [SerializeField] private Vector2 minMaxFov;
        [SerializeField] private float fovChangeSpeed;
        private void Update()
        {
            if (_rb.IsBoosting)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, minMaxFov.y, fovChangeSpeed * Time.deltaTime);
            }
            else if (cmv_FlyCam.m_Lens.FieldOfView > minMaxFov.x)
            {
                cmv_FlyCam.m_Lens.FieldOfView = Mathf.Lerp(cmv_FlyCam.m_Lens.FieldOfView, minMaxFov.x, fovChangeSpeed * Time.deltaTime);
            }
            
        }
    }
}
