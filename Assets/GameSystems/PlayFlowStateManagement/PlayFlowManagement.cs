using System;
using BasicTools.InjectorMaster;
using UnityEngine;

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

        private void Awake()
        {
            InjectorMaster.CreateDependency(this);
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
