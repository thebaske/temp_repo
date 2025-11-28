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
        }

        public void UseFlyCam()
        {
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
    }
}
