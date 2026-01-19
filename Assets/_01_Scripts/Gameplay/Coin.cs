using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int moneyAmountToAdd;
        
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
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.Show(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            CoinSave.Instance.MarkCollected(transform.name);
            gameObject.SetActive(false);
        }
    }
}
