using _01_Scripts.Gameplay;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using UnityEngine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Mechanic A: Surface-based velocity spending with fragility curve.
    /// Velocity decays each frame based on surface type (ground/water/sand/uphill)
    /// with a preservation curve that makes low velocity more fragile.
    /// Ported from 0_main branch.
    /// </summary>
    public class VelocitySpendStrategy : IVelocityStrategy
    {
        // Internal state
        private float _slidingLaunch;
        private float _lerpedFragilityMultiplier = 1f;
        private bool _wasAirborne = true;
        private float _gracePeriod = 0.5f;
        private float _gracePeriodCounter = 3f;

        public void SpendVelocityCapacity(VelocityStrategyContext ctx)
        {
            if (!ctx.IsGrounded)
            {
                _slidingLaunch = ctx.Projectile.GetProjectileVelocity();
                ctx.Predictor.SetVelocityCapacity(_slidingLaunch);
                ctx.VelocityCapacity = _slidingLaunch;
                _gracePeriodCounter = _gracePeriod;
            }

            if (ctx.IsGrounded && _gracePeriodCounter > 0f)
            {
                _gracePeriodCounter -= Time.deltaTime;
                return;
            }

            if (ctx.VelocityCapacity <= 0 || ctx.LaunchForceMagnitude <= 0 || ctx.IsBoosting) return;

            // Calculate velocity ratio for preservation curve
            float velocityRatio = BTools.RemapValues(_slidingLaunch, 0f, 0f, 1f, ctx.VelocityCapacity);
            if (ctx.CurrentSurface == SurfaceTypes.Air)
            {
                velocityRatio = 0;
            }

            var preservationCurve = ctx.GameplaySettings.velocityUsageSettings.velocityPreservationCurve;
            float preservationCoefficient = preservationCurve != null
                ? preservationCurve.Evaluate(velocityRatio)
                : 1f;

            float fragilityMultiplier = Mathf.Max(1f, 1f / Mathf.Max(0.01f, preservationCoefficient));

            // Lerped fragility: resets to 1 when airborne, ramps toward curve target when grounded
            if (ctx.CurrentSurface == SurfaceTypes.Air)
            {
                _lerpedFragilityMultiplier = 1f;
                _wasAirborne = true;
            }
            else
            {
                if (_wasAirborne)
                {
                    _wasAirborne = false;
                }

                _lerpedFragilityMultiplier = Mathf.Lerp(
                    _lerpedFragilityMultiplier,
                    fragilityMultiplier,
                    ctx.GameplaySettings.velocityUsageSettings.fragilityLerpSpeed * ctx.DeltaTime);
            }

            float baseSpendRate;
            float surfaceMultiplier = 1f;

            if (ctx.CurrentSurface == SurfaceTypes.Water)
            {
                baseSpendRate = ctx.Controller.GetBaseVelocitySpendRate();
                surfaceMultiplier = ctx.Controller.GetWaterSpendRate();
            }
            else if (ctx.CurrentSurface == SurfaceTypes.Sand)
            {
                baseSpendRate = ctx.Controller.GetBaseVelocitySpendRate();
                surfaceMultiplier = ctx.Controller.GetSandSpendRate();
            }
            else
            {
                baseSpendRate = 0f;
                if (ctx.VelocityCapacity > 55)
                {
                    surfaceMultiplier = ctx.Controller.GetAirSpend();
                }
            }

            // Uphill slopes spend velocity faster
            if (ctx.GroundRaycaster.GetSlopeAngle > 5f && ctx.CurrentSurface != SurfaceTypes.Water)
            {
                float uphillMultiplier = ctx.Controller.GetUphillSlopeRate();
                surfaceMultiplier += uphillMultiplier;
            }

            // Combine: surface + lerped fragility
            float finalSpendRate = (baseSpendRate + surfaceMultiplier) * _lerpedFragilityMultiplier;
            float spendAmount = finalSpendRate * ctx.DeltaTime;
            ctx.VelocityCapacity = Mathf.Max(0, ctx.VelocityCapacity - spendAmount);
        }

        public float GetPitchRecoveryCap(VelocityStrategyContext ctx)
        {
            return _slidingLaunch;
        }
    }
}
