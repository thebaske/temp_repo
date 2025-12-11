using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Helpers
{
    public class UIButtonSceneLoader : MonoBehaviour
    {
        [SerializeField] private SceneLoaderManager.SceneID sceneToLoad;

        public void LoadScene()
        {
            if (SceneLoaderManager.Instance != null)
            {
                SceneLoaderManager.Instance.LoadScene(sceneToLoad);
            }
            else
            {
                Debug.LogError("SceneLoaderManager is not initialized.");
            }
        }
    }
}