using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DataSystem;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GemWorld : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private MeshRenderer meshRenderer;
        [Header("Settings")]
        [SerializeField, ReadOnly] private string saveId;
        [SerializeField] private int amountToAdd;
        [SerializeField] private float rotationSpeed = 9f;
        [SerializeField] private float collectToPlayerDuration;
        [SerializeField] private Ease collectToPlayerEase;
        
        [Header("Events")]
        [SerializeField] private GameEvent OnGemCollected;
        
        private string _name;
        private bool _collected;
        
        public bool IsBeingCollected { get; private set; }
        
        private void Start()
        {
            if (string.IsNullOrEmpty(saveId))
                Debug.LogError("Gem doesnt have saveId!");

            _name = $"Gem_{saveId}";
            
            if (CoinSave.Instance.IsCollected(_name))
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
        
        public void CollectToPlayer(Transform player)
        {
            IsBeingCollected = true;
            
            Vector3 startPos = transform.position;

            DOVirtual.Float(0f, 1f, collectToPlayerDuration, t =>
                {
                    transform.position = Vector3.Lerp(startPos, player.position, t);
                })
                .SetEase(collectToPlayerEase)
                .OnComplete(OnCollected);
        }
        
        private void OnCollected()
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddGems(amountToAdd);
            CoinPickupDisplay.Instance.ShowGem(amountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            
            CoinSave.Instance.MarkCollected(_name);
            
            GameManager.Instance.CurrencyCollectedOnRun(Bank.Currency.Gems, amountToAdd);
            
            OnGemCollected.RaiseInt(1);
            
            gameObject.SetActive(false);
        }
        
        public void SetupSaveId()
        {
            saveId = System.Guid.NewGuid().ToString();
        }

        [Button]
        public void CreateNewSaveId()
        {
            saveId = System.Guid.NewGuid().ToString();
        }
        
        public string GetSaveId() => saveId;
    }
}