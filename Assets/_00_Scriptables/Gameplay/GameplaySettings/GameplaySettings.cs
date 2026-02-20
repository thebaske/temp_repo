using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameplaySettings/Settings")]
    public class GameplaySettings : ScriptableObject
    {
        public ProjectileSettings projectileSettings;
        public VelocityUsageSettings velocityUsageSettings;
    }
}

