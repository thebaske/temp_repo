using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using UnityEngine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Mechanic B: Distance-based envelope system.
    /// Velocity capacity lerps toward launchSpeed * envelope, where envelope is
    /// determined by how far along the level the player has traveled relative
    /// to the upgrade-determined target distance %.
    /// </summary>
    public class DistanceEnvelopeStrategy : IVelocityStrategy
    {
        private float _envelopeTarget;
        private SurfaceTypes _prevSurface = SurfaceTypes.Air;

        public float EnvelopeTarget => _envelopeTarget;

        public void SpendVelocityCapacity(VelocityStrategyContext ctx)
        {
            if (ctx.LaunchForceMagnitude <= 0 || ctx.IsBoosting) return;

            //Debug.LogError("CLamp how much it can shed the speed per hit in the sand, and shed immediately than let go. ");
            float envelope = 1f;
            if (DistanceTracker.Instance != null)
            {
                float distanceProgress = DistanceTracker.Instance.AccumulatedPathProgress;
                float launchPower = ctx.Controller.GetLaunchPower();
                float pullRatio = ctx.LaunchForceMagnitude / Mathf.Max(0.001f, launchPower);
                envelope = ctx.Controller.GetDistanceEnvelopeMultiplier(distanceProgress, pullRatio);
            }

            _envelopeTarget = ctx.LaunchForceMagnitude * envelope;

            float lerpSpeed = ctx.IsGrounded
                ? ctx.GameplaySettings.projectileSettings.groundEnvelopeLerpSpeed
                : ctx.GameplaySettings.projectileSettings.airEnvelopeLerpSpeed;

            // Sand penalty: one-shot on entry. Latches until player leaves sand (to Water
            // or Air), then re-arms for the next sand contact.
            if (ctx.CurrentSurface == SurfaceTypes.Sand && _prevSurface != SurfaceTypes.Sand)
            {
                ctx.Controller.AddBoostDistanceGain(
                    -ctx.GameplaySettings.projectileSettings.sandDistancePenaltyPerSecond);
            }
            _prevSurface = ctx.CurrentSurface;

            // Always move toward envelope target
            ctx.VelocityCapacity = Mathf.MoveTowards(ctx.VelocityCapacity, _envelopeTarget, lerpSpeed * ctx.DeltaTime);
        }

        public float GetPitchRecoveryCap(VelocityStrategyContext ctx)
        {
            return _envelopeTarget;
        }
    }
}
