using System;
using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
namespace GameSystems.Onboard
{
    public class OnboardHandler : MonoBehaviour
    {
        [SerializeField] private string onboardSlide, onboardBooster;
        [SerializeField] private GameObject onboardBoosterObject;
        [SerializeField] private GameObject onboardSlideObject;
        [SerializeField] private Button boosterButton;
        [SerializeField] private Projectile projectile;
        private PlayFlowManagement playFlow;
        
        private BoosterUpgrade _boosterUpgrade;
        
        private Coroutine _slideCoroutine;

        private void OnEnable()
        {
            if (!PlayerPrefs.HasKey(onboardBooster) || !PlayerPrefs.HasKey(onboardSlide))
            {
                InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
            }
        }

        private void OnDisable()
        {
            if (Projectile.Instance != null)
                Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void Start()
        {
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnCrashed()
        {
            if (_slideCoroutine != null)
                StopCoroutine(_slideCoroutine);
            
            onboardBoosterObject.SetActive(false);
            onboardSlideObject.SetActive(false);
        }

        [Button("Delete onboard prefs")]
        private void DeletePrefs()
        {
            PlayerPrefs.DeleteKey(onboardSlide);
            PlayerPrefs.DeleteKey(onboardBooster);
        }
        
        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            playFlow = obj;
            playFlow.OnPlayStateChanged += PlayFlowChanged;
        }

        private void PlayFlowChanged(PlayState ps)
        {
            if (ps == PlayState.Play)
            {
                if (!PlayerPrefs.HasKey(onboardBooster) && _boosterUpgrade.CurrentLevel > 0)
                {
                    onboardBoosterObject.SetActive(true);
                    boosterButton.onClick.AddListener(OnboardBoosterPassed);
                }

                if (!PlayerPrefs.HasKey(onboardSlide) && !projectile.IsControlTaken)
                {
                    onboardSlideObject.SetActive(true);
                    StopAllCoroutines();
                    _slideCoroutine = StartCoroutine(AwaitPlayerSlideInput());
                }
                
            }
            else
            {
                onboardBoosterObject.SetActive(false);
                onboardSlideObject.SetActive(false);
                
            }
        }
        
        private IEnumerator AwaitPlayerSlideInput()
        {
            while (!projectile.IsControlTaken)
            {
                if (!onboardSlideObject.activeSelf)
                {
                    onboardSlideObject.SetActive(true);
                }
                yield return null;
            }
            OnboardSlidePassed();
        }

        private void OnboardSlidePassed()
        {
            int amountOfSlides = PlayerPrefs.GetInt("SlideTimes", 0);
            if (PlayerPrefs.HasKey("SlideTimes") && amountOfSlides >= 3)
            {
                PlayerPrefs.SetString(onboardSlide, "passed");
            }
            else
            {
                amountOfSlides++;
                PlayerPrefs.SetInt("SlideTimes", amountOfSlides);
            }
            onboardSlideObject.SetActive(false);
        }
        
        public void OnboardBoosterPassed()
        {
            PlayerPrefs.SetString(onboardBooster, "passed");
            onboardBoosterObject.SetActive(false);
            boosterButton.onClick.RemoveListener(OnboardBoosterPassed);
        }
    }
}
