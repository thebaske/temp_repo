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
        [Header("References")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private Animator boardAnimator;
        [SerializeField] private SurfaceBasedAudioPlayer bounceSource;
        [SerializeField] private Projectile projectile;

        private Glider _gliderInUse;
        private Animator _gliderAnimator;
        private Animator _boosterAnimator;

        
        // Private
        private bool _useAnimationSwitcher;
        private bool? _isGliding;
        private BoosterUpgrade _boosterUpgradeReference;
        private PlayerState _currentPlayerState;
        private PlayFlowManagement _playFlow;

        private const float LaunchAnimationDelay = 1f;
        
        private static readonly int ShouldClose = Animator.StringToHash("ShouldClose");
        private static readonly int UseGliding = Animator.StringToHash("UseGliding");
        private static readonly int StopIdle = Animator.StringToHash("StopIdle");
        private static readonly int GliderFlyHash = Animator.StringToHash("glider_fly");
        private static readonly int GliderOppeningHash = Animator.StringToHash("glider_open_up");
        private static readonly int Bounce = Animator.StringToHash("character_sliding_bump");
        private static readonly int AirBorne = Animator.StringToHash("AirTime");
        
        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashed += OnCrashed;
            bounceSource.OnBounce += PlayBounce;
            _boosterUpgradeReference = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void PlayBounce()
        {
            characterAnimator.CrossFade(Bounce, 0.2f);
        }

        private void PlayAirTime(bool value)
        {
            characterAnimator.SetBool(AirBorne, value);
        }
        private void InjectPlayFlow(PlayFlowManagement pfm)
        {
            _playFlow = pfm;
            _playFlow.OnPlayerStateChanged += OnPlayerStateChanged;
        }

        private void OnPlayerStateChanged(PlayerState state)
        {
            _currentPlayerState = state;
            PlayAirTime(state == PlayerState.AirBorne);
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashed -= OnCrashed;
            if (_playFlow != null)
                _playFlow.OnPlayerStateChanged -= OnPlayerStateChanged;
        }

        private void OnLaunched()
        {
            characterAnimator.SetTrigger(StopIdle);
            boardAnimator.SetTrigger(StopIdle);
            _gliderAnimator.SetTrigger(StopIdle);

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
        }

        public bool IsGliderAnimationFinished()
        {
            AnimatorStateInfo stateInfo = _gliderAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.shortNameHash == GliderFlyHash || stateInfo.shortNameHash == GliderOppeningHash)
            {
                return true;
            }
            return false;
        }

        private void ApplyAnimationStates(bool isGliding)
        {
            // When gliding: Glider is open (ShouldClose: false), Boost is open - Only if Unlocked - (ShouldClose: false), Board is closed (ShouldClose: true)
            // When sliding: Glider is closed (ShouldClose: true), Boost is closed - Only if Unlocked - (ShouldClose: true), Board is open (ShouldClose: false)
            _gliderAnimator.SetBool(ShouldClose, !isGliding);
            _gliderInUse.EmitTrail(isGliding);

            if (_boosterAnimator != null)
                _boosterAnimator.SetBool(ShouldClose, !isGliding);

            boardAnimator.SetBool(ShouldClose, isGliding);
            if (isGliding && (projectile.LastBoostSource == BoostSourceType.Booster || projectile.LastBoostSource == BoostSourceType.Geyser || projectile.LastBoostSource == BoostSourceType.JumpPad))
            {
                characterAnimator.CrossFade("character_gliding_loop", 0.6f, 0);
                characterAnimator.SetBool(UseGliding, true);
            }
            else
            {
                characterAnimator.SetBool(UseGliding, isGliding);  
            }
            
        }

        public void SetGliderAnimator(Animator animator) => _gliderAnimator = animator;

        public void SetBoosterAnimator(Animator animator) => _boosterAnimator = animator;
        
        public void SetGlider(Glider glider) => _gliderInUse = glider;
    }
}
