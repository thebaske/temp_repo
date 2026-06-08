using System;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DataSystem;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [Header("Settings")] 
        [SerializeField, ReadOnly] private string saveId;
        [SerializeField] private int moneyAmountToAdd;
        [SerializeField] private float rotationSpeed = 9f;
        [SerializeField] private float collectToPlayerDuration;
        [SerializeField] private Ease collectToPlayerEase;
        
        [Header("Events")]
        [SerializeField] private GameEvent OnCoinCollected;

        private string _name;
        private bool _collected;
        
        private GameObject _visual;

        public bool HasVisual { get; private set; }

        public bool IsBeingCollected { get; private set; }
        
        public bool IsDisabled { get; set; }
        
        public Vector3 MyPos { get; private set; }
        
        private void Start()
        {
            if (string.IsNullOrEmpty(saveId))
                Debug.LogError("Coin doesnt have saveId!");

            _name = $"Coin_{saveId}";
            
            MyPos = transform.position;
            
            if (CoinSave.Instance.IsCollected(_name))
            {
                gameObject.SetActive(false);
            }
            else
            {
                InjectorMaster.GetDependency<CoinDriver>(InjectCoinDriver);
            }
        }

        private void InjectCoinDriver(CoinDriver coinDriver)
        {
            coinDriver.InjectCoin(this);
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
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.ShowCoin(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            
            CoinSave.Instance.MarkCollected(_name);
            
            GameManager.Instance.CurrencyCollectedOnRun(Bank.Currency.Money, moneyAmountToAdd);
            
            SoundManager.Instance.PlayCoinCollectSfx();
            GlobalParticlePlayer.Instance.PlayCoinCollectParticle(transform.position);
            
            OnCoinCollected.RaiseInt(1);
            
            gameObject.SetActive(false);
        }
        
        public void SetVisual(GameObject visual)
        {
            _visual = visual;
            HasVisual = true;
        }

        public GameObject GetVisual()
        {
            return _visual;
        }

        public void ClearVisual()
        {
            _visual = null;
            HasVisual = false;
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

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(transform.position, 3f);
            }
        }
    }
}