namespace GameSystems.SlingShot
{
    /// <summary>
    /// Strategy interface for AB testing velocity mechanics.
    /// VelocitySpend: surface-based spending with fragility curve.
    /// DistanceEnvelope: distance-progress-based envelope system.
    /// </summary>
    public interface IVelocityStrategy
    {
        /// <summary>
        /// Called each FixedUpdate to process velocity capacity changes.
        /// Implementations modify velocityCapacity on the predictor.
        /// </summary>
        void SpendVelocityCapacity(VelocityStrategyContext ctx);

        /// <summary>
        /// Returns the cap for pitch recovery (nose-down velocity recovery).
        /// VelocitySpend: slidingLaunch. DistanceEnvelope: envelopeTarget.
        /// </summary>
        float GetPitchRecoveryCap(VelocityStrategyContext ctx);
    }
}
