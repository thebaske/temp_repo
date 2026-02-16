using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GemWorld : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private MeshRenderer meshRenderer;
        [Header("Settings")]
        [SerializeField] private int amountToAdd;
        private bool _collected;
        
        private void Start()
        {
            if (CoinSave.Instance.IsCollected(transform.name))
                gameObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddGems(amountToAdd);
            CoinPickupDisplay.Instance.ShowGem(amountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            
            CoinSave.Instance.MarkCollected(transform.name);
            
            GameManager.Instance.CurrencyCollectedOnRun(Bank.Currency.Gems, amountToAdd);
            
            gameObject.SetActive(false);
        }
    }
}