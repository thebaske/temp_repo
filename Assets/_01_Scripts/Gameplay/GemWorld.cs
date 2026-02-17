using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GemWorld : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private MeshRenderer meshRenderer;
        [Header("Settings")]
        [SerializeField] private int amountToAdd;
        public float rotationSpeed = 9f;
        private bool _collected;
        
        public bool IsBeingCollected { get; private set; }
        
        private void Start()
        {
            if (CoinSave.Instance.IsCollected(transform.name))
            {
                gameObject.SetActive(false);
            }
            else
            {
                InjectorMaster.GetDependency<GemDriver>(InjectGemDriver);
            }
        }

        private void InjectGemDriver(GemDriver gemDriver)
        {
            gemDriver.InjectGem(this);
        }

        public void RotateDriver(float deltaTime)
        {
            transform.Rotate(Vector3.up, rotationSpeed * deltaTime);
        }
        
        public void CollectToPlayer(Transform player, float duration)
        {
            IsBeingCollected = true;
            
            Vector3 startPos = transform.position;

            DOVirtual.Float(0f, 1f, duration, t =>
                {
                    transform.position = Vector3.Lerp(startPos, player.position, t);
                })
                .SetEase(Ease.Linear)
                .OnComplete(OnCollected);
        }
        
        private void OnCollected()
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