using System;
using System.Collections;
using System.Transactions;
using BasicCore.Helpers;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace GameSystems
{
    [Flags]
    public enum PlayState
    {
        None    = 0,
        PrePlay = 1 << 0,
        Launch  = 1 << 1,
        Play    = 1 << 2,
        Finish  = 1 << 3
    }
    public class PlayFlowManagement : MonoBehaviour
    {
        public Action<PlayState> OnPlayStateChanged;
        [SerializeField] private PlayState currentCurrentPlayState;

        public PlayState CurrentPlayState => currentCurrentPlayState;
        private IEnumerator Start()
        {
            yield return null;
            currentCurrentPlayState = PlayState.Launch;
            InjectorMaster.CreateDependency(this);
            LaunchState();
            //PrePlay();
            //subscribe to input events so it gets listend 
        }

        public void PrePlay()
        {
            currentCurrentPlayState = PlayState.PrePlay;
            OnPlayStateChanged?.Invoke(currentCurrentPlayState);
        }

        public void SetState(PlayState playState)
        {
            currentCurrentPlayState = playState;
            OnPlayStateChanged?.Invoke(currentCurrentPlayState);
        }
        public void LaunchState()
        {
            currentCurrentPlayState = PlayState.Launch;
            OnPlayStateChanged?.Invoke(currentCurrentPlayState);
        }
        public void StartPlay()
        {
            currentCurrentPlayState = PlayState.Play;
            OnPlayStateChanged?.Invoke(currentCurrentPlayState);
        }

        public void FinishPlay()
        {
            currentCurrentPlayState = PlayState.Finish;
            OnPlayStateChanged?.Invoke(currentCurrentPlayState);
        }
    }
}
