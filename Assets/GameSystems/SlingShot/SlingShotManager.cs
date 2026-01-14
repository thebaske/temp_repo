using System;
using System.Collections;
using BasicCore.BasicTools.SoundDropDown;
using BasicCore.Helpers;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace GameSystems.SlingShot
{
    public class SlingShotManager : MonoBehaviour
    {
        public SlingShotAnchor leftAnchor, rightAnchor;
        //[SerializeField] private SlingshotControler controler;
        //[SerializeField] private Projectile projectile;
        [SerializeField] private Transform human;
        public UnityAction OnStartDragging;
        public UnityAction OnLaunched;
        public UnityAction OnFinished;
        [SerializeField] private PlayFlowManagement playFlowManagement;
        [SerializeField]private bool launched = false;

        public float PullCapacity => 0f;//controler.PullCapacity;
        //public float Speed => projectile.Speed;
        public void Initialize()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        IEnumerator HandleInputSubscription()
        {
            while (!InputReader.IsInputReady)
            {
                yield return null;
            }
            
            while (InputHelper.instance.IsTouching)
            {
                yield return null;
            }
            
            InputReader.OnMove += OnInputMove;
            InputReader.OnRelease += OnRelease;
            InputReader.OnTap += OnTap;
            //projectile.OnFinished += PlayerFinishedTheRunHandler;
            
        }
        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            playFlowManagement = obj;
            StartCoroutine(HandleInputSubscription());
        }

        public Transform GetPlayer => human;
        
        private void PlayerFinishedTheRunHandler()
        {
            OnFinished?.Invoke();
            playFlowManagement.FinishPlay();
        }
        private void OnTap(InputHelper.FingerData f)
        {
            if (launched) return;
            
            //controler.Setup();
            OnStartDragging?.Invoke();
        }

        public void Reset()
        {
            launched = false;
        }
        private void OnDisable()
        {
            InputReader.OnMove -= OnInputMove;
            InputReader.OnRelease -= OnRelease;
            InputReader.OnTap -= OnTap;
        }
        private void OnRelease(InputHelper.FingerData f)
        {
            if (launched) return;
            
            //controler.OnLaunchRequest();
            OnLaunched?.Invoke();
            launched = true;
            playFlowManagement.StartPlay();
            if (Sounder.sound != null)
            {
                Sounder.sound.Play("Launch");
            }
        }
        private void OnInputMove(InputHelper.FingerData f)
        {
            if (launched) return;
            //controler.PullInProgress(new Vector2(f.delta.x, f.delta.y));   
        } 
    }
}
