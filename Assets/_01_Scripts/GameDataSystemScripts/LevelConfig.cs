using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Gameplay/LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        public int level;
        [Space] 
        public LevelPrefab levelPrefab;
    }
}
