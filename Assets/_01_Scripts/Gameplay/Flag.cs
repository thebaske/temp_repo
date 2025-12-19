using System;
using _01_Scripts.Managers;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Flag : MonoBehaviour
    {
        [Header("Flag Settings")]
        [SerializeField] private TMP_Text distanceTxt;
        [SerializeField] private Vector3 flagOffset = Vector3.zero;
        [SerializeField] private string flagDistanceFormat = "{0:0} M";
        [SerializeField] private ParticleSystem coinBurstParticle;

        private void Start()
        {
            Projectile.Instance.OnCrashStopped += OnCrashStopped;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashStopped -= OnCrashStopped;
        }

        private void OnCrashStopped()
        {
            PlaceFlag();
        }

        private void PlaceFlag()
        {
            Vector3 flagPos = Projectile.Instance.GetRagdollRoot().position + flagOffset;
            transform.position = flagPos;

            float distance = DistanceTracker.Instance.CurrentDistance;
            distanceTxt.text = string.Format(flagDistanceFormat, distance);
            
            coinBurstParticle.Play();
            SoundManager.Instance.PlayCoinsDropSfx();
        }
    }
}
