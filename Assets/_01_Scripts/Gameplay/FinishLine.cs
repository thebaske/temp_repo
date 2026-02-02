using System;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class FinishLine : MonoBehaviour
    {
        [SerializeField] private MeshRenderer finishLineMeshRenderer;
        
        private CinemachineVirtualCamera _finishLineCam;
        private CinemachineBrain _brain;

        private void Start()
        {
            _brain = Camera.main.GetComponent<CinemachineBrain>();
            _finishLineCam = CamController.Instance.GetFinishLineCam();
            InjectorMaster.CreateDependency(this);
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
            finishLineMeshRenderer.enabled = false;
            SwitchToFinishCamera();
            Projectile.Instance.SetToFinishLineState();
            GameManager.Instance.CallLevelFinished();
        }
    }
}
