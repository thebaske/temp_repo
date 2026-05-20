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

        // Per-launch cache for airborne floor-extension. _proximityFloor is the curve input
        // at which the envelope equals MinAirSpeedInAir/launchSpeed — used to back-solve the
        // target distance needed to sustain the floor at the player's current distanceProgress.
        private bool _launchCacheValid;
        private float _proximityFloor;
        private float _baseTargetCache;

        public float EnvelopeTarget => _envelopeTarget;

        public void SpendVelocityCapacity(VelocityStrategyContext ctx)
        {
            if (ctx.LaunchForceMagnitude <= 0 || ctx.IsBoosting) return;
            
            if (!_launchCacheValid)
            {
                var pSettings = ctx.GameplaySettings.projectileSettings;
                float minAirSpeed = ctx.Projectile.GetMinAirSpeedInAir();
                float envelopeFloor = Mathf.Clamp(minAirSpeed / ctx.LaunchForceMagnitude, 0.001f, 0.999f);
                _proximityFloor = InvertCurve(pSettings.distanceDropCurve, envelopeFloor);
                float launchPower0 = ctx.Controller.GetLaunchPower();
                float pullRatio0 = ctx.LaunchForceMagnitude / Mathf.Max(0.001f, launchPower0);
                _baseTargetCache = ctx.Controller.GetBaseTargetPercent(pullRatio0);
                _launchCacheValid = true;
            }

            // Airborne floor-extension: ensure envelope at current distanceProgress yields a
            // capacity of at least MinAirSpeedInAir by pushing _bonusDistancePercent up just
            // enough. Aligns envelope-driven cap with the in-air floor, eliminating the
            // landing cliff.
            if (!ctx.IsGrounded && DistanceTracker.Instance != null && ctx.playerState != PlayerState.AirBorne)
            {
                float dp = DistanceTracker.Instance.AccumulatedPathProgress;
                float requiredTarget = dp / Mathf.Max(0.001f, _proximityFloor);
                float delta = (requiredTarget - _baseTargetCache) - ctx.Controller.BonusDistancePercent;
                if (delta > 0f)
                {
                    ctx.Controller.AddBoostDistanceGain(delta);
                }
            }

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
                float sandPenalty = -ctx.Controller.GetSandPenalty();
                TrackValue.TrackDynamic("Sand penalty ", sandPenalty.ToString());
                ctx.Controller.AddBoostDistanceGain(
                    sandPenalty);
            }
            _prevSurface = ctx.CurrentSurface;

            // Death-zone drain: once capacity has fallen below the ragdoll-trigger
            // threshold, commit to dying — drain at a flat rate instead of lerping
            // toward envelope target (which a late distance-gain could otherwise
            // pull back up and fight the death). Skipped during AirBorne free-fall
            // so cliff drops don't engage death-slowdown. IsBoosting is handled by
            // the early-return at the top of this method.
            float deathThreshold = ctx.Projectile.GetVelocityThresholdToActivateRagdoll();
            if (ctx.VelocityCapacity < deathThreshold && ctx.playerState != PlayerState.AirBorne)
                ctx.VelocityCapacity -= 16f * ctx.DeltaTime;
            else
                ctx.VelocityCapacity = Mathf.MoveTowards(ctx.VelocityCapacity, _envelopeTarget, lerpSpeed * ctx.DeltaTime);
        }

        public float GetPitchRecoveryCap(VelocityStrategyContext ctx)
        {
            return _envelopeTarget;
        }

        // Binary search for the input p such that curve.Evaluate(p) ≈ targetY. Assumes a
        // monotonically decreasing curve on [0,1], which distanceDropCurve is by design.
        private static float InvertCurve(AnimationCurve curve, float targetY, int iterations = 24)
        {
            float lo = 0f, hi = 1f;
            for (int i = 0; i < iterations; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if (curve.Evaluate(mid) > targetY) lo = mid;
                else hi = mid;
            }
            return (lo + hi) * 0.5f;
        }
    }
}
