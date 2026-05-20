using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Shared context passed to IVelocityStrategy implementations each frame.
    /// Contains references and state needed by both strategies.
    /// </summary>
    public class VelocityStrategyContext
    {
        // References (set once)
        public Projectile Projectile;
        public ProjectileController Controller;
        public VelocityHeightPredictor Predictor;
        public GroundRaycaster GroundRaycaster;
        public GameplaySettings GameplaySettings;

        public PlayerState playerState;
        // Per-frame state (updated before strategy call)
        public float VelocityCapacity;
        public float LaunchForceMagnitude;
        public SurfaceTypes CurrentSurface;
        public bool IsGrounded;
        public bool IsBoosting;
        public float DeltaTime;
        public float CurrentSpeed;
    }
}
