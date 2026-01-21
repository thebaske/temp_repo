using System;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Flag : MonoBehaviour, ISaveData
    {
        [Header("Flag Settings")]
        [SerializeField] private Vector3 flagOffset = Vector3.zero;
        [SerializeField] private ParticleSystem coinBurstParticle;

        private Vector3 _lastSavedPos;

        private void Awake()
        {
            LoadData();
        }
        public void ResetData()
        {
            ES3.DeleteKey($"{transform.name}_lastSavedPos");
        }
        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
        }

        public void PositionFlagToLastSavedPos()
        {
            transform.position = _lastSavedPos;
        }
        
        public void RaiseFlag()
        {
            Vector3 flagPos = Projectile.Instance.GetRagdollRoot().position + flagOffset;
            transform.position = flagPos;
            _lastSavedPos = flagPos;
            
            coinBurstParticle.Play();
            SoundManager.Instance.PlayCoinsDropSfx();
        }

        public void SaveData()
        {
            ES3.Save($"{transform.name}_lastSavedPos", _lastSavedPos);
        }

        public void LoadData()
        {
            _lastSavedPos = ES3.Load($"{transform.name}_lastSavedPos", new Vector3(0f, 0f, -1000f));
        }
    }
}
