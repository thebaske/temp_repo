using System;
using BasicCore.BasicTools.SoundDropDown;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class SlingShotSoundHandler : MonoBehaviour
    {
        [SerializeField] private SlingShotManager manager;
        [SerializeField] private SoundLooperBase looperBase;

        private void Update()
        {
            looperBase.AddClipScrub(manager.PullCapacity);
        }
    }
}
