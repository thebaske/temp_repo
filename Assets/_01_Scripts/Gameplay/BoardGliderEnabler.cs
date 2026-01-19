using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoardGliderEnabler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private GameObject boardsHolder;
        [SerializeField] private GameObject gliderHolder;
        [Header("Settings")]
        [SerializeField] private float distanceFromGroundToEnableGlider;

        private bool _useBoardGliderDisabler;
        
        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        private void OnLaunched()
        {
            _useBoardGliderDisabler = true;
        }

        private void FixedUpdate()
        {
            BoardGliderDisabler();
        }

        private void BoardGliderDisabler()
        {
            if (!_useBoardGliderDisabler) return;
            
            if (groundRaycaster.GroundDistance > distanceFromGroundToEnableGlider)
            {
                if (!gliderHolder.activeSelf)
                    gliderHolder.SetActive(true);
                if (boardsHolder.activeSelf)
                    boardsHolder.SetActive(false);
            }
            else
            {
                if (gliderHolder.activeSelf)
                    gliderHolder.SetActive(false);
                if (!boardsHolder.activeSelf)
                    boardsHolder.SetActive(true);
            }
        }
    }
}
