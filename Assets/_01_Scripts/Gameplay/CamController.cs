using System;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CamController : MonoBehaviour
    {
        public CinemachineVirtualCamera upgradesCam;
        public CinemachineVirtualCamera launchCam;
        public CinemachineVirtualCamera flyCam;
        
        [Header("Camera Follow")]
        [SerializeField] private Transform cameraFollowTarget;
        [SerializeField] private Flag flagReference;
        [SerializeField] private float yFollowSpeed = 5f;
        [SerializeField] private float yOffset = 0f;
        
        public CinemachineVirtualCamera CurrentCam { get; private set; }

        private Projectile _projectile;
        private Transform _followSource;
        
        public static CamController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;

            CurrentCam = upgradesCam;
            upgradesCam.gameObject.SetActive(true);
            launchCam.gameObject.SetActive(false);
            flyCam.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            _projectile.OnCrashStopped -= OnCrashStopped;
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _followSource = _projectile.transform;
            _projectile.OnCrashStopped += OnCrashStopped;
        }
        
        private void OnCrashStopped()
        {
            _followSource = flagReference.transform;
        }

        private void LateUpdate()
        {
            CamFollowerUpdate();
        }
        
        private void CamFollowerUpdate()
        {
            Vector3 pos = cameraFollowTarget.position;

            pos.x = _followSource.position.x;
            pos.z = _followSource.position.z;

            float targetY = _followSource.position.y + yOffset;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * yFollowSpeed);

            cameraFollowTarget.position = pos;
        }

        public void UseFlyCam()
        {
            // 1) Make flyCam start from the current camera position/rotation
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                flyCam.ForceCameraPosition(mainCam.transform.position, mainCam.transform.rotation);
            }

            // 2) Switch cams
            CurrentCam.gameObject.SetActive(false);
            flyCam.gameObject.SetActive(true);
            CurrentCam = flyCam;
        }

        public void UseLaunchCam()
        {
            CurrentCam.gameObject.SetActive(false);
            launchCam.gameObject.SetActive(true);
            CurrentCam = launchCam;
        }

        public void ChangeFollowSource(Transform source)
        {
            _followSource = source;
        }
    }
}
