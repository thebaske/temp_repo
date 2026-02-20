using _00_Scriptables.Gameplay.GameplaySettings;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameplaySettingsProvider : MonoBehaviour
    {
        public GameplaySettings gameplaySettings;
        
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        
            InjectorMaster.CreateDependency(this);
        }
    }
}
