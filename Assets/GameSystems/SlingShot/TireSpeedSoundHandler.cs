using System;
using _01_Scripts.Gameplay;
using BasicCore.BasicTools.SoundDropDown;
using BasicTools;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class TireSpeedSoundHandler : MonoBehaviour
    {
        [SerializeField] private Projectile projectile;
        [SerializeField] private SoundLooperBase soundLooper;
        private void LateUpdate()
        {
            // float speedModifier = BTools.RemapValues(0, 60, 0f, 2f, projectile.Speed);
            // soundLooper.SetAutoplay(projectile.IsLaunched);
            // if (projectile.IsLaunched)
            // {
            //     soundLooper.ModifySpeed(speedModifier);
            // }
        }
    }
}
