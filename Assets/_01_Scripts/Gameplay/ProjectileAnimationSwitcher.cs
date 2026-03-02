using System;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class ProjectileAnimationSwitcher : MonoBehaviour
    {
        private static readonly int ShouldClose = Animator.StringToHash("ShouldClose");
        private static readonly int UseGliding = Animator.StringToHash("UseGliding");
        private static readonly int StopIdle = Animator.StringToHash("StopIdle");

        private const float LaunchAnimationDelay = 1f;

        [Header("References")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private Animator boardAnimator;
        [SerializeField] private Animator gliderAnimator;
        [SerializeField] private Animator boosterAnimator;

        private bool _useAnimationSwitcher;
        private bool? _isGliding;
        private BoosterUpgrade _boosterUpgradeReference;
        private PlayerState _currentPlayerState;

        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashed += OnCrashed;

            _boosterUpgradeReference = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }
        private PlayFlowManagement playFlow;
        private void InjectPlayFlow(PlayFlowManagement pfm)
        {
            playFlow = pfm;
            playFlow.OnPlayerStateChanged += OnPlayerStateChanged;
        }

        private void OnPlayerStateChanged(PlayerState state)
        {
            _currentPlayerState = state;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashed -= OnCrashed;
            if (playFlow != null)
                playFlow.OnPlayerStateChanged -= OnPlayerStateChanged;
        }

        private void OnLaunched()
        {
            characterAnimator.SetTrigger(StopIdle);
            boardAnimator.SetTrigger(StopIdle);
            gliderAnimator.SetTrigger(StopIdle);

            ApplyAnimationStates(true);
            DOVirtual.DelayedCall(LaunchAnimationDelay, () =>
            {
                _useAnimationSwitcher = true;
            }, false);
        }

        private void OnCrashed()
        {
            characterAnimator.enabled = false;
            _useAnimationSwitcher = false;
        }

        private void FixedUpdate()
        {
            UpdateAnimationStates();
        }

        private bool upliftSent = false;
        private void UpdateAnimationStates()
        {
            if (!_useAnimationSwitcher) return;

            bool shouldGlide = _currentPlayerState == PlayerState.Flying
                            || _currentPlayerState == PlayerState.Launching;

            if (_boosterUpgradeReference.UsingBooster)
                shouldGlide = true;

            // Only update animators if the state has actually changed
            if (_isGliding == shouldGlide) return;

            _isGliding = shouldGlide;
            ApplyAnimationStates(shouldGlide);
            UpdateUpliftSent(shouldGlide);
        }

        private void UpdateUpliftSent(bool shouldGlide)
        {
            if (shouldGlide && !upliftSent)
            {
                upliftSent = true;
                Projectile.Instance.UpliftCoroutine();
            }

            if (!shouldGlide)
            {
                upliftSent = false;
            }
        }

        private readonly int GLIDER_FLY_HASH = Animator.StringToHash("glider_fly");
        private readonly int GLIDER_OPPENING_HASH = Animator.StringToHash("glider_open_up");

        public bool IsGliderAnimationFinished()
        {
            AnimatorStateInfo stateInfo = gliderAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.shortNameHash == GLIDER_FLY_HASH || stateInfo.shortNameHash == GLIDER_OPPENING_HASH)
            {
                return true;
            }
            return false;
        }

        private void ApplyAnimationStates(bool isGliding)
        {
            // When gliding: Glider is open (ShouldClose: false), Boost is open - Only if Unlocked - (ShouldClose: false), Board is closed (ShouldClose: true)
            // When sliding: Glider is closed (ShouldClose: true), Boost is closed - Only if Unlocked - (ShouldClose: true), Board is open (ShouldClose: false)
            gliderAnimator.SetBool(ShouldClose, !isGliding);

            if (boosterAnimator != null)
                boosterAnimator.SetBool(ShouldClose, !isGliding);

            boardAnimator.SetBool(ShouldClose, isGliding);
            characterAnimator.SetBool(UseGliding, isGliding);
        }

        public void SetGliderAnimator(Animator animator) => gliderAnimator = animator;

        public void SetBoosterAnimator(Animator animator) => boosterAnimator = animator;
    }
}
