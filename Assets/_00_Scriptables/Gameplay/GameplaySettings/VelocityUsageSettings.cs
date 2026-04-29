using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [System.Serializable]
    public class VelocityUsageSettings
    {
        [HideInInspector, NonSerialized]
        public VelocityMechanicType ActiveMechanic = VelocityMechanicType.DistanceEnvelope;

        [Header("Slope Settings")]
        [Tooltip("Maximum slope angle for velocity bonus/penalty")]
        public float maxSlopeAngle = 45f;
        [Tooltip("Percentage bonus when going downhill (0.05 = 5%)")]
        public float downhillBoostPercent = 0.05f;
        [Tooltip("Percentage penalty when going uphill (0.10 = 10%)")]
        public float uphillPenaltyPercent = 0.10f;
        // [Tooltip("Slope detection distance")]
        // public float slopeDetectionDistance = 3f;
       

        [Header("Pitch Flight Model")]
        [Tooltip("Maximum nose-up angle in degrees (climb — trades speed for height)")]
        public float maxPitchAngle = 30f;

        [Tooltip("Maximum nose-down angle in degrees (dive — trades height for speed)")]
        public float maxDiveAngle = 30f;

        [Tooltip("How fast the nose pitches up when holding joystick up (higher = snappier)")]
        public float pitchUpSpeed = 8f;

        [Tooltip("How fast the nose dives down when holding joystick down (higher = snappier)")]
        public float diveSpeed = 8f;

        [Tooltip("How fast the nose returns to level flight when the joystick is released (higher = snappier)")]
        public float pitchReturnSpeed = 8f;

        [Tooltip("Snap-back speed (units/sec) used by the pitch FORCE only when the player is not actively pitching (joystick released, OR upward input dampened to ~0 by the height-ceiling system). The visual pitch (currentPitchAngle) keeps using pitchReturnSpeed for smooth feel; force uses this value to snap to 0 quickly so upward AddForce doesn't keep applying after input has effectively ended.")]
        public float pitchForcedReturnSpeed = 6f;

        [Tooltip("Climb/dive force magnitude (acceleration), clamped from velocityCapacity:\n  capacity ≤ X → force = X (floor: minimum lift authority at low speeds)\n  X < capacity < Y → force = capacity (tracks live)\n  capacity ≥ Y → force = Y (ceiling: prevents over-pitch at high upgrades)")]
        public Vector2 pitchVerticalForceMinMax = new Vector2(40f, 130f);

        [Tooltip("How fast momentum capacity drains per second when pitching up at max angle")]
        public float pitchDrainRate = 80f;

        [Tooltip("How fast momentum capacity recovers per second when pitching down at max angle")]
        public float pitchRecoveryRate = 60f;

        [Tooltip("Curve mapping pitch intensity (0=level, 1=max angle) to drain multiplier.\nSteeper curve = gentle at small angles, aggressive at extremes")]
        public AnimationCurve pitchDrainCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Curve mapping pitch intensity (0=level, 1=max angle) to recovery multiplier")]
        public AnimationCurve pitchRecoveryCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Velocity capacity ratio (0-1 of launch speed) below which stall begins")]
        [Range(0.05f, 0.5f)]
        public float stallThreshold = 0.15f;

        [Tooltip("Drive force multiplier during stall (0 = no forward push, 0.1 = 10%)")]
        [Range(0f, 0.5f)]
        public float stallDriveMultiplier = 0.05f;

        [Tooltip("Joystick Y deadzone - below this value pitch is not applied")]
        [Range(0.05f, 0.3f)]
        public float pitchDeadzone = 0.1f;

        [Tooltip("How far above stallThreshold the nose-up angle starts fading. At stallThreshold the allowed pitch-up is 0. At stallThreshold + this value it's full maxPitchAngle.")]
        [Range(0.05f, 0.8f)]
        public float pitchAngleFadeRange = 0.3f;

        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [Header("Velocity Preservation (VelocitySpend mechanic only)")]
        [Tooltip(
            "Curve defining how velocity preservation changes based on current speed.\nX: Velocity ratio (0-1, where 1 = initial launch speed)\nY: Preservation coefficient (1 = normal spend, 0 = max spend)")]
        public AnimationCurve velocityPreservationCurve;

        [ShowIf("@ActiveMechanic == VelocityMechanicType.VelocitySpend")]
        [Tooltip("How fast the fragility multiplier lerps toward the curve target after landing. Higher = faster ramp-up.")]
        public float fragilityLerpSpeed = 2f;

    }
}
