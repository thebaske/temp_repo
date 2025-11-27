using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "UnlockableFeatureSO", menuName = "Gameplay/UnlockableFeatureSO")]
    public class UnlockableFeatureSO : ScriptableObject
    {
        public int unlockLevel;
        public Sprite iconSprite;
        public Sprite iconOverlaySprite;
        [TextArea]
        public string featureDescription;
    }
}