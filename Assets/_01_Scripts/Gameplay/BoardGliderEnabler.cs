using System;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoardGliderEnabler : MonoBehaviour
    {
        private static readonly int ShouldClose = Animator.StringToHash("ShouldClose");

        [Header("References")]
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private GameObject boardsHolder;
        [SerializeField] private Animator gliderAnimator;
        [Header("Settings")]
        [SerializeField] private float distanceFromGroundToEnableGlider;

        private bool _useBoardGliderDisabler;
        private bool _gliderIsClosed;
        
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
            DOVirtual.DelayedCall(1f, () =>
            {
                _useBoardGliderDisabler = true;
            }, false);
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
                if (_gliderIsClosed)
                {
                    _gliderIsClosed = false;
                    gliderAnimator.SetBool(ShouldClose, false);
                }
            }
            else
            {
                if (!_gliderIsClosed)
                {
                    _gliderIsClosed = true;
                    gliderAnimator.SetBool(ShouldClose, true);
                }
            }
        }
    }
}
