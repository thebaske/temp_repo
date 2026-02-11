using System;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int moneyAmountToAdd;
        public float rotationSpeed = 9f;
        private Projectile player;
        private bool _collected;
        
        [SerializeField, ReadOnly]
        private string coinId;
        
#if UNITY_EDITOR
        // Used only to detect duplication in editor
        [SerializeField, HideInInspector]
        private string editorInstanceToken;
#endif

        public string CoinId => coinId;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
                return;

            // First time creation
            if (string.IsNullOrEmpty(editorInstanceToken))
            {
                AssignNewIdentity();
                return;
            }

            // Detect duplication:
            // When object is duplicated, Unity copies serialized fields,
            // but instance ID changes. We compare stored token with a fresh one.
            string currentToken = GetEditorObjectToken();

            if (editorInstanceToken != currentToken)
            {
                AssignNewIdentity();
            }
        }

        private void AssignNewIdentity()
        {
            coinId = System.Guid.NewGuid().ToString();
            editorInstanceToken = GetEditorObjectToken();

            EditorUtility.SetDirty(this);
        }

        private string GetEditorObjectToken()
        {
            // InstanceID is stable during editor session
            // and changes on duplication
            return gameObject.GetInstanceID().ToString();
        }
#endif
        
        private void Start()
        {
            if (CoinSave.Instance.IsCollected($"Coin_{coinId}"))
                gameObject.SetActive(false);

            InjectorMaster.GetDependency<CoinDriver>(InjectCoinDriver);
        }

        private void InjectCoinDriver(CoinDriver obj)
        {
            obj.InjectCoin(this);
            
        }

        public void RotateDriver(float deltaTime)
        {
            transform.Rotate(Vector3.up, rotationSpeed * deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.Show(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            
            CoinSave.Instance.MarkCollected($"Coin_{coinId}");
            
            gameObject.SetActive(false);
        }
    }
}