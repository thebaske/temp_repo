using System;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class UpgradesManager : MonoBehaviour
    {
        // ---------------- GLIDER UPGRADE (AIR TIME) ----------------

        [Header("Glider Upgrade (Air Time)")]
        [Tooltip("Upgrade level for glider (0 = no boost).")]
        [SerializeField] private int gliderLevel = 0;

        [Header("Airborne Speed Boost")]
        [SerializeField] private float airborneForwardBoost = 0.3f;      // base boost
        [SerializeField] private float airborneBoostPerLevel = 0.5f;     // upgrade scaling

        [Tooltip("Base upward acceleration during boost (at level 0).")]
        [SerializeField] private float baseLift = 0f;

        [Tooltip("Extra upward acceleration per glider level.")]
        [SerializeField] private float liftPerLevel = 0.8f;

        [Tooltip("Base duration of glider boost after launch (seconds).")]
        [SerializeField] private float baseBoostDuration = 0.6f;

        [Tooltip("Extra boost duration per glider level (seconds).")]
        [SerializeField] private float boostDurationPerLevel = 0.25f;

        private float _gliderBoostTimeRemaining = 0f;

        // ---------------- BOARD UPGRADE (SURFACE GLIDE) ----------------

        [Header("Board Upgrade (Surface Glide)")]
        [Tooltip("Upgrade level for board (better glide on water/sand).")]
        [SerializeField] private int boardLevel = 0;

        [Tooltip("Base drag when sliding on surface (what you previously had on Rigidbody.drag).")]
        [SerializeField] private float baseSurfaceDrag = 0.8f;

        [Tooltip("How much of surface drag is reduced per board level (0-1).")]
        [SerializeField, Range(0f, 0.5f)] private float dragReductionPerLevel = 0.12f;

        [Tooltip("Minimum drag when fully upgraded (prevents infinite sliding).")]
        [SerializeField] private float minSurfaceDrag = 0.1f;

        [Tooltip("Air drag when fully airborne (usually small or zero).")]
        [SerializeField] private float airDrag = 0.02f;

        public static UpgradesManager Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        public float GetCalculatedSurfaceDrag()
        {
            // On water or grounded: use reduced surface drag based on board level
            float factor = 1f - dragReductionPerLevel * boardLevel;
            // factor in [minFactor, 1]
            float minFactor = minSurfaceDrag / Mathf.Max(baseSurfaceDrag, 0.0001f);
            factor = Mathf.Clamp(factor, minFactor, 1f);

            return baseSurfaceDrag * factor;
        }
        
        public float GetAirborneForwardBoost() => airborneForwardBoost + airborneBoostPerLevel * gliderLevel;
        
        public float GetCalculatedGliderLift() => baseLift + liftPerLevel * gliderLevel;
        
        public float GetGliderBoostDuration() => baseBoostDuration + gliderLevel * boostDurationPerLevel;
        
        public float GetBaseAirDrag() => airDrag;
        
        public float GetBaseSurfaceDrag() => baseSurfaceDrag;
    }
}
