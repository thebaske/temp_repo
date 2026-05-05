using System;
using System.Collections;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CamController : MonoBehaviour
    {
        [Header("Cameras")]
        [SerializeField] private CinemachineVirtualCamera upgradesCam;
        [SerializeField] private CinemachineVirtualCamera upgradeShowcaseCam;
        [SerializeField] private CinemachineVirtualCamera launchCam;
        [SerializeField] private CinemachineVirtualCamera flyCam;
        [SerializeField] private CinemachineVirtualCamera dieCam;
        [SerializeField] private CinemachineVirtualCamera finishLineCam;
        
        [Header("Camera Follow")]
        [SerializeField] private Transform cameraFollowTarget;
        [SerializeField] private Transform camUpgradeFollowDefault;
        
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
        private Camera _mainCam;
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
            _mainCam = Camera.main;
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _followSource = _projectile.transform;
            
            _projectile.OnCrashed += OnCrashed;
        }

        private void OnCrashed()
        {
            _stopNoiseUse = true;
            _noise.m_AmplitudeGain = 0f;
            UseDieCam();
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

        public void UseUpgradeCam(Action onDone = null)
        {
            ChangeToCamera(upgradesCam, onDone);
        }
        
        public void UseFlyCam(Action onDone = null)
        {
            ChangeToCamera(flyCam, onDone);
        }

        public void UseLaunchCam(Action onDone = null)
        {
            ChangeToCamera(launchCam, onDone);
        }

        public void UseDieCam(Action onDone = null)
        {
            ChangeToCamera(dieCam, onDone);
        }
        
        public void UseFinishLineCam(Action onDone = null)
        {
            ChangeToCamera(finishLineCam, onDone);
        }

        public void UseUpgradeShowcaseCam(UpgradeShowcaseSettings upgradeShowcaseSettings, Action onDone = null)
        {
            upgradeShowcaseCam.Follow = upgradeShowcaseSettings.trackTarget != null ? upgradeShowcaseSettings.trackTarget : camUpgradeFollowDefault;
            
            var framing = upgradeShowcaseCam.GetCinemachineComponent<CinemachineFramingTransposer>();
            
            if (framing != null)
            {
                framing.m_TrackedObjectOffset = upgradeShowcaseSettings.trackedObjectOffset;
                framing.m_CameraDistance = upgradeShowcaseSettings.camDistance;
            }
            
            upgradeShowcaseCam.transform.rotation = Quaternion.Euler(upgradeShowcaseSettings.camRot);

            ChangeToCamera(upgradeShowcaseCam, onDone);
        }

        private void ChangeToCamera(CinemachineVirtualCamera cam, Action onDone)
        {
            CurrentCam.gameObject.SetActive(false);
            cam.gameObject.SetActive(true);
            CurrentCam = cam;
            StartCoroutine(TrackMainCamTransition(cam, onDone));
        }

        public void ChangeFollowSource(Transform source)
        {
            _followSource = source;
        }
        
        private IEnumerator TrackMainCamTransition(CinemachineVirtualCamera virtualCamera, Action onDone)
        {
            while (Vector3.Distance(_mainCam.transform.position, virtualCamera.transform.position) > 1f)
            {
                yield return null;
            }
            
            onDone?.Invoke();
        }
        
        public CinemachineVirtualCamera GetFinishLineCam() => finishLineCam;
    }
}
