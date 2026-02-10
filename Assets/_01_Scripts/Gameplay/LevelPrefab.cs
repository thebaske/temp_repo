using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class LevelPrefab : MonoBehaviour
    {
        [SerializeField] private FinishLine finishLine;
        
        public FinishLine GetFinishLine() => finishLine;
    }
}
