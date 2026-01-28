using System;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class ProjectileAnimationSwitcher : MonoBehaviour
    {
        private static readonly int ShouldClose = Animator.StringToHash("ShouldClose");
        private static readonly int UseGliding = Animator.StringToHash("UseGliding");
        private static readonly int FlyIdle = Animator.StringToHash("FlyIdle");

        [Header("References")]
        [SerializeField] private GroundRaycaster groundRaycaster;
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private Animator boardAnimator;
        [SerializeField] private Animator gliderAnimator;
        [Header("Settings")]
        [SerializeField] private float distanceFromGroundToEnableGlider;

        private bool _useAnimationSwitcher;
        
        private bool _gliderIsClosed;
        private bool _boardIsClosed;
        
        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnLaunched()
        {
            characterAnimator.SetTrigger(FlyIdle);
            
            DOVirtual.DelayedCall(1f, () =>
            {
                _useAnimationSwitcher = true;
            }, false);
        }

        private void OnCrashed()
        {
            characterAnimator.enabled = false;
        }

        private void FixedUpdate()
        {
            BoardGliderDisabler();
        }

        private void BoardGliderDisabler()
        {
            if (!_useAnimationSwitcher) return;
            
            // Fly
            if (groundRaycaster.GroundDistance > distanceFromGroundToEnableGlider)
            {
                if (_gliderIsClosed)
                {
                    _gliderIsClosed = false;
                    gliderAnimator.SetBool(ShouldClose, false);
                }
                
                if (!_boardIsClosed)
                {
                    _boardIsClosed = true;
                    boardAnimator.SetBool(ShouldClose, true);
                }
                
                characterAnimator.SetBool(UseGliding, true);
            }
            // Slide
            else
            {
                if (!_gliderIsClosed)
                {
                    _gliderIsClosed = true;
                    gliderAnimator.SetBool(ShouldClose, true);
                }
                
                if (_boardIsClosed)
                {
                    _boardIsClosed = false;
                    boardAnimator.SetBool(ShouldClose, false);
                }
                
                characterAnimator.SetBool(UseGliding, false);
            }
        }
    }
}
