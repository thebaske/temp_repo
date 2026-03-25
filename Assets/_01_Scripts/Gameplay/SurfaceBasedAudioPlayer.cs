using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Gameplay
{
    public class SurfaceBasedAudioPlayer : MonoBehaviour
    {
        [SerializeField] private GroundRaycaster groundRaycaster;
        public UnityAction OnBounce;
        private float _fadeSpeed;
        private float _waterVol;
        private float _sandVol;
        private float _airVol;
        private SurfaceTypes _targetSurface;
        private LayerMask _lastLayer;
        private SoundManager _soundManager;
        private Projectile _projectile;
        private bool _shouldUpdateVolume;
        [SerializeField] private AnimationCurve speedBasedCurve;
        private void Awake()
        {
            _soundManager = SoundManager.Instance;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
            _projectile.OnLaunched += OnLaunched;
            
            GameManager.Instance.OnLevelWon += OnLevelWon;
            
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => 
                _fadeSpeed = provider.gameplaySettings.generalGameplaySettings.surfaceContactAudioFadeSpeed);
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            _projectile.OnLaunched -= OnLaunched;
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnLaunched()
        {
            DOVirtual.DelayedCall(1f, () => _shouldUpdateVolume = true, false);
        }

        private void OnCrashed()
        {
            _shouldUpdateVolume = false;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
        }

        private void OnLevelWon()
        {
            _shouldUpdateVolume = false;
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);
        }

        private void UpdateVolumes()
        {
            _targetSurface = groundRaycaster.Surface;
            
            float waterTarget = _targetSurface == SurfaceTypes.Water ? 1f : 0f;
            float sandTarget = _targetSurface == SurfaceTypes.Sand ? 1f : 0f;
            float airTarget = _targetSurface == SurfaceTypes.Air ? 1f : 0f;

            _waterVol = Mathf.MoveTowards(_waterVol, waterTarget, _fadeSpeed * Time.deltaTime);
            _sandVol = Mathf.MoveTowards(_sandVol, sandTarget, _fadeSpeed * Time.deltaTime);
            _airVol = Mathf.MoveTowards(_airVol, airTarget, _fadeSpeed * Time.deltaTime);
            //float watervolumeUsable = _waterVol;
            if (waterTarget > 0)
            {
                float remapped =
                    BTools.RemapValues(80f, 0f, 0f, 1f, Mathf.Clamp(_projectile.ProjectileVelocity.magnitude, 0f, 80f));
                _waterVol = speedBasedCurve.Evaluate(remapped);
            }

            if (sandTarget > 0)
            {
                float remapped =
                    BTools.RemapValues(80f, 0f, 0f, 1f, Mathf.Clamp(_projectile.ProjectileVelocity.magnitude, 0f, 80f));
                _sandVol = speedBasedCurve.Evaluate(remapped);
            }
            _soundManager.GetWaterSoundController().SetVolume(_waterVol);
            _soundManager.GetSandSoundController().SetVolume(_sandVol);
            _soundManager.GetAirborneSoundController().SetVolume(_airVol);
        }

        private void WaterVolumeSpeedBased()
        {
            
        }
        private void LateUpdate()
        {
            if (!_shouldUpdateVolume) return;
            ReadLayerPlayAudio();
            UpdateVolumes();
        }

        private void ReadLayerPlayAudio()
        {
            if (_lastLayer != groundRaycaster.CurrentLayer)
            {
                _lastLayer = groundRaycaster.CurrentLayer;
            }
            else
            {
                return;
            }
            
            if (groundRaycaster.Surface == SurfaceTypes.Sand)
            {
                _soundManager.PlayGroundHitSfx();
                OnBounce?.Invoke();
            }
            if (groundRaycaster.Surface == SurfaceTypes.Water)
            {
                _soundManager.PlayWaterHitSfx();
            }
        }
    }
}
