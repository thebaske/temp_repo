using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GlobalParticlePlayer : MonoBehaviour
    {
        [SerializeField] private ParticleSystem coinCollectParticle;
        
        public static GlobalParticlePlayer Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void PlayCoinCollectParticle(Vector3 position)
        {
            Instantiate(coinCollectParticle, position, Quaternion.identity);
        }
    }
}
