using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameSystems.SlingShot
{
    public class TrackPull : MonoBehaviour
    {
        [SerializeField] private Vector2 pullrangeUI;
        [SerializeField] private Image fillImage;
        [SerializeField] private SlingshotController manager;
        [SerializeField] private TMP_Text percentageText;
        [SerializeField] private GameObject dragHand;
        [SerializeField] private PlayState validPlayStates;

        private bool _handShown;
        private bool _canUpdateHand;
        private PlayFlowManagement _playFlow;
        
        private void OnEnable()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            _playFlow = obj;
            _playFlow.OnPlayStateChanged += HandlePlayStateChanged;
            HandlePlayStateChanged(_playFlow.CurrentPlayState);
        }
        
        private void HandlePlayStateChanged(PlayState ps)
        {
            if ((validPlayStates & ps) != ps)
            {
                _canUpdateHand = false;
                dragHand.SetActive(false);
            }
        }
        
        private void Start()
        {
            _canUpdateHand = true;
            GameManager.Instance.OnLaunchReady += OnLaunchReady;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnLaunchReady -= OnLaunchReady;
        }

        private void OnLaunchReady()
        {
            _canUpdateHand = true;
            dragHand.SetActive(true);
        }

        private void Update()
        {
            fillImage.fillAmount = BTools.RemapValues(0f, 1f, pullrangeUI.x, pullrangeUI.y, manager.PullCapacity);
            percentageText.text = (manager.PullCapacity * 100).ToString("f0") + "%";

            if (!_canUpdateHand) return;
            
            if (fillImage.fillAmount <= pullrangeUI.x && !_handShown)
            {
                _handShown = true;
                dragHand.SetActive(true);
            }
            else if (fillImage.fillAmount > 0 && _handShown)
            {
                _handShown = false;
                dragHand.SetActive(false);
            }
        }
    }
}
