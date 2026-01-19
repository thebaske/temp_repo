using System;
using _01_Scripts.Managers;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class FinishLine : MonoBehaviour
    {
        private CinemachineVirtualCamera _finishLineCam;
        private CinemachineBrain _brain;

        private void Start()
        {
            _brain = Camera.main.GetComponent<CinemachineBrain>();
            _finishLineCam = CamController.Instance.GetFinishLineCam();
        }

        public void SwitchToFinishCamera()
        {
            // Get the actual rendered camera transform
            Transform currentCamTransform = _brain.OutputCamera.transform;

            // Copy position & rotation
            _finishLineCam.transform.position = currentCamTransform.position;
            _finishLineCam.transform.rotation = currentCamTransform.rotation;

            CamController.Instance.UseFinishLineCam();
        }
        
        private void OnTriggerEnter(Collider other)
        {
            SwitchToFinishCamera();
            Projectile.Instance.SetToFinishLineState();
            GameManager.Instance.CallLevelFinished();
        }
    }
}
