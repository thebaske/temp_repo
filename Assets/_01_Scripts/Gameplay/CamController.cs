using System;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CamController : MonoBehaviour
    {
        public CinemachineVirtualCamera launchCam;
        public CinemachineVirtualCamera flyCam;

        public CinemachineVirtualCamera CurrentCam { get; private set; }

        public static CamController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;

            CurrentCam = launchCam;
            launchCam.gameObject.SetActive(true);
            flyCam.gameObject.SetActive(false);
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
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                launchCam.ForceCameraPosition(mainCam.transform.position, mainCam.transform.rotation);
            }

            CurrentCam.gameObject.SetActive(false);
            launchCam.gameObject.SetActive(true);
            CurrentCam = launchCam;
        }
    }
}
