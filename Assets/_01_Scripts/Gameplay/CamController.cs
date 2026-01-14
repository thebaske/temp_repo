using System;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CamController : MonoBehaviour
    {
        [Header("Cameras")]
        [SerializeField] private CinemachineVirtualCamera upgradesCam;
        [SerializeField] private CinemachineVirtualCamera launchCam;
        [SerializeField] private CinemachineVirtualCamera flyCam;
        [SerializeField] private CinemachineVirtualCamera dieCam;
        [SerializeField] private CinemachineVirtualCamera boardUpgradeCam;
        [SerializeField] private CinemachineVirtualCamera gliderUpgradeCam;
        [SerializeField] private CinemachineVirtualCamera slingshotUpgradeCam;
        [SerializeField] private CinemachineVirtualCamera boosterUpgradeCam;
        
        [Header("Camera Follow")]
        [SerializeField] private Transform cameraFollowTarget;
        [SerializeField] private Flag flagReference;
        
        [Header("Speed Mapping")]
        [Tooltip("Speed at which camera reaches max distance")]
        [SerializeField] private float camMaxDistanceSpeed;
        [Tooltip("Speed at which camera shake starts")]
        [SerializeField] private float noiseStartSpeed;
        
        [Header("Noise")]
        [SerializeField] private float maxNoiseAmplitude = 1f;
        [SerializeField] private float noiseSmooth = 5f;

        [SerializeField] private bool disableNoise;
        
        public CinemachineVirtualCamera CurrentCam { get; private set; }

        // Private
        private Projectile _projectile;
        private Transform _followSource;
        
        // For camera shake - noise
        private CinemachineBasicMultiChannelPerlin _noise;
        private float _currentNoiseAmplitude;
        private bool _stopNoiseUse;
        
        public static CamController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;

            CurrentCam = upgradesCam;
            upgradesCam.gameObject.SetActive(true);
            launchCam.gameObject.SetActive(false);
            flyCam.gameObject.SetActive(false);
            dieCam.gameObject.SetActive(false);
            
            _noise = flyCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            _projectile.OnCrashStopped -= OnCrashStopped;
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _followSource = _projectile.transform;
            
            _projectile.OnCrashed += OnCrashed;
            _projectile.OnCrashStopped += OnCrashStopped;
        }

        private void OnCrashed()
        {
            _stopNoiseUse = true;
            _noise.m_AmplitudeGain = 0f;
            UseDieCam();
        }

        private void OnCrashStopped()
        {
            _followSource = flagReference.transform;
        }

        private void FixedUpdate()
        {
            float speed = _projectile.GetProjectileVelocity();
            if (_projectile.HasCrashed)
                speed = _projectile.RagdollVelocity;
            
            CamFollowerUpdate();
            UpdateCameraShakeNoise(speed);
        }
        
        private void CamFollowerUpdate()
        {
            cameraFollowTarget.position = _followSource.position;
        }
        
        private void UpdateCameraShakeNoise(float speed)
        {
            if (disableNoise) return;
            
            if (_stopNoiseUse) return;
            
            float targetAmplitude = 0f;

            if (speed >= noiseStartSpeed)
            {
                float noiseT = Mathf.Clamp01((speed - noiseStartSpeed) / (camMaxDistanceSpeed - noiseStartSpeed));

                targetAmplitude = Mathf.Lerp(0f, maxNoiseAmplitude, noiseT);
            }

            _currentNoiseAmplitude = Mathf.Lerp(
                _currentNoiseAmplitude,
                targetAmplitude,
                Time.deltaTime * noiseSmooth
            );

            _noise.m_AmplitudeGain = _currentNoiseAmplitude;
        }

        public void UseUpgradeCam()
        {
            ChangeToCamera(upgradesCam);
        }
        
        public void UseFlyCam()
        {
            ChangeToCamera(flyCam);
        }

        public void UseLaunchCam()
        {
            ChangeToCamera(launchCam);
        }

        public void UseDieCam()
        {
            ChangeToCamera(dieCam);
        }

        public void UseBoardUpgradeCam()
        {
            ChangeToCamera(boardUpgradeCam);
        }
        
        public void UseGliderUpgradeCam()
        {
            ChangeToCamera(gliderUpgradeCam);
        }

        public void UseSlingshotUpgradeCam()
        {
            ChangeToCamera(slingshotUpgradeCam);
        }
        
        public void UseBoosterUpgradeCam()
        {
            ChangeToCamera(boosterUpgradeCam);
        }

        private void ChangeToCamera(CinemachineVirtualCamera cam)
        {
            CurrentCam.gameObject.SetActive(false);
            cam.gameObject.SetActive(true);
            CurrentCam = cam;
        }

        public void ChangeFollowSource(Transform source)
        {
            _followSource = source;
        }
    }
}
