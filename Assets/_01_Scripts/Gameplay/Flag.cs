using System;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Flag : MonoBehaviour, ISaveData
    {
        private Vector3 _lastSavedPos;
        [SerializeField] private Animator animator;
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
            Vector3 flagPos = Projectile.Instance.GetRagdollRoot().position;
            transform.position = flagPos;
            _lastSavedPos = flagPos;
            animator.enabled = true;
            animator.Play(0);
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
