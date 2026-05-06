using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.Managers;
using BasicCore.BasicTools.SoundDropDown;
using BasicTools;
using BasicTools.InjectorMaster;
using Cinemachine;
using GameSystems;
using GameSystems.SlingShot;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace _01_Scripts.Gameplay
{
    public class SlingshotController : MonoBehaviour
    {
        public UnityAction OnLaunched;
        public UnityAction OnFinished;
        [SerializeField] private float pullCapacity;
        public float PullCapacity => pullCapacity;
        [SerializeField] private Transform projectile_Player;
        [SerializeField] private ProjectileController projectileController;
        public Transform GetPlayer => projectile_Player;
        [Header("References")] 
        public Transform centerAnchor; // The pocket red part that must follow rubber midpoint
        [SerializeField] private SlingshotUpgrade upgradeReference;
        [SerializeField] private Launcher launcherBrain;

        [Header("Slingshot Settings")] public float limitStretchSide;
        public float limitStretchFront;
        public float limitStretchBack;
        public float dragSensitivity;
        public float yOffsetForLaunch = 0f;
        [SerializeField] private Vector2 cameraMinMaxFOV;
        [SerializeField] private CinemachineVirtualCamera virtualCamFOV;
        [SerializeField] private float hapticPlayIntervals;

        [SerializeField] private SoundClipScrubber looperBase;
        // ---- Private ----
        private Projectile _projectile;
        private Transform _projectileTrans;
        private Vector3 _projectileStartPos;
        private Vector2 _pressStartPos;
        private bool _canLaunch;
        private bool _isDragging;
        private bool _isProjectileLaunched;
        private InputManager _inputManager;
        private GameManager _gameManager;
        
        private Coroutine _hapticCoroutine;

        private void Awake()
        {
            _inputManager = InputManager.Instance;
        }

        private void OnEnable()
        {
            _inputManager.OnPressStart += OnPressStart;
            _inputManager.OnPressEnd += OnPressEnd;
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlowManagement);
            InjectorMaster.GetDependency<ProjectileController>(InjectProjectileControler);
            InjectorMaster.GetDependency<GameManager>(InjectGameManager);
        }

        private void InjectGameManager(GameManager obj)
        {
            _gameManager = obj;
            _gameManager.OnLaunchReady += OnLaunchReady;
        }

        private void OnLaunchReady()
        {
            _canLaunch = true;
        }

        private void InjectProjectileControler(ProjectileController obj)
        {
            projectileController = obj;
        }

        private void InjectPlayFlowManagement(PlayFlowManagement obj)
        {
            obj.OnPlayStateChanged += SetActiveState;
        }

        private void OnDisable()
        {
            _inputManager.OnPressStart -= OnPressStart;
            _inputManager.OnPressEnd -= OnPressEnd;
            _gameManager.OnLaunchReady -= OnLaunchReady;
        }
        
        [SerializeField] private PlayState playState;
        private void SetActiveState(PlayState state)
        {
            playState = state;
        }
        private void OnPressStart(Vector2 value)
        {
            if (playState != PlayState.Launch) return;
            if (!_canLaunch || _isProjectileLaunched) return;

            OnInputTap(value);
        }

        private bool launchCriteriaAchieved = false;
        private void OnPressEnd(Vector2 obj)
        {
            launchCriteriaAchieved = PullCapacity >= 0.11f;
            if (_isDragging)
            {
                Release();
                StopCoroutine(_hapticCoroutine);
            }
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _projectileTrans = _projectile.transform;
            _projectileStartPos = _projectileTrans.position;
        }

        private void Update()
        {
            if (_isDragging)
            {
                DragProjectileXZ();
                looperBase.SetClipScrub(pullCapacity);
            }
                
        }

        private void OnInputTap(Vector2 screenPosition)
        {
            if (!IsPointerOverUIObject(screenPosition))
            {
                _pressStartPos = screenPosition;
                TryBeginDrag();
            }
            else
            {
                // Ui
            }
        }
        
        private static bool IsPointerOverUIObject(Vector2 screenPosition)
        {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = screenPosition;
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.Count > 0;
        }
        
        private void TryBeginDrag()
        {
            if (_isDragging) return;

            _isDragging = true;

            SoundManager.Instance.ActivateSlingshotStretchSfx(true);
                    
            _hapticCoroutine = StartCoroutine(HapticFeedbackRoutine());
        }

        private void DragProjectileXZ()
        {
            Vector2 currentPos = _inputManager.ScreenPosition;
            Vector2 delta = currentPos - _pressStartPos;

            float dx = (delta.x / Screen.width) * dragSensitivity;
            float dz = (delta.y / Screen.height) * dragSensitivity;
            float usableStretchSide = BTools.RemapValues(0f, 1f, 1f, limitStretchSide, pullCapacity);

            // Feel multiply dz by a Z-limit value (use the larger one)
            float dzMultiplier = dz * (dz >= 0f ? limitStretchFront : limitStretchBack);

            Vector3 offset = new Vector3(dx * usableStretchSide, 0f, dzMultiplier);

            // Clamp X and Z
            offset.x = Mathf.Clamp(offset.x, -usableStretchSide, usableStretchSide);
            offset.z = Mathf.Clamp(offset.z, -limitStretchBack, limitStretchFront);

            Vector3 newPos = _projectileStartPos + offset;
            newPos.y = _projectileStartPos.y;

            // Rotate projectile
            Vector3 aimDir = _projectileStartPos - newPos;
            aimDir.y = 0f;

            if (aimDir.sqrMagnitude > 0.0001f)
                _projectile.GetModelVisual().forward = (transform.position - centerAnchor.position).normalized.FlattenedXZ();

            _projectileTrans.position = newPos;
            pullCapacity = BasicTools.BTools.RemapValues(limitStretchBack, limitStretchFront, 1f, 0f,
                (_projectileStartPos - _projectileTrans.position).magnitude);
            pullCapacity = Mathf.Clamp(pullCapacity, 0f, 1f);
            virtualCamFOV.m_Lens.FieldOfView =
                BTools.RemapValues(0f, 1f, cameraMinMaxFOV.x, cameraMinMaxFOV.y, pullCapacity);
            centerAnchor.position = newPos.WithY(transform.position.y);
        }

        private Vector3 _launchDirection;

        private void Release()
        {
            _isDragging = false;
            if (launchCriteriaAchieved)
            {
                _isProjectileLaunched = true;
            }

            _launchDirection = new Vector3(
                _projectileStartPos.x - _projectileTrans.position.x,
                yOffsetForLaunch,
                _projectileStartPos.z - _projectileTrans.position.z);

            OnLaunchRequest();
            if (launchCriteriaAchieved)
            {
                
                SoundManager.Instance.PlaySlingshotReleaseSfx();
            }
            SoundManager.Instance.ActivateSlingshotStretchSfx(false);
        }

        private IEnumerator HapticFeedbackRoutine()
        {
            while (true)
            {
                HapticCaller.Instance.PlayLightHaptic();
                yield return new WaitForSeconds(hapticPlayIntervals);
            }
        }

        private float highestNumber = 0;
        [SerializeField] private float currentDistance;
        [SerializeField] private float pull, angle;
        private Coroutine _launchRoutine;

        public void OnLaunchRequest()
        {
            // If a launch is already happening, stop it to prevent overlapping movements
            if (_launchRoutine != null)
            {
                StopCoroutine(_launchRoutine);
            }

            _launchRoutine = StartCoroutine(LaunchRoutine());
        }

        private IEnumerator LaunchRoutine()
        {
            Vector3 pulledStartPos = centerAnchor.position;
            Vector3 restTargetPos = transform.position;

            float elapsed = 0f;
            float duration = 0.6f; // Adjust for snap speed
            bool launched = false;
    
            // Track the elastic value of the previous frame
            float prevElasticT = 0f;

            pull = 0;
            angle = 0;

            // We keep the loop running to finish the visual wobble even after launch
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // Calculate current elastic position factor
                float elasticT = CalculateElasticOutFactor(t);

                // 1. Update Position
                centerAnchor.position = Vector3.LerpUnclamped(pulledStartPos, restTargetPos, elasticT);

                // 2. Launch Logic (Peak Detection)
                if (!launched)
                {
                    // CHECK: Have we passed the center (1.0) AND did we just start moving back?
                    // elasticT < prevElasticT means the value is dropping (retracting)
                    // prevElasticT > 1.0f ensures we don't trigger during the initial pull-forward phase
                    if (prevElasticT > 1.0f && elasticT < prevElasticT)
                    {
                        if (launchCriteriaAchieved)
                        {
                            launcherBrain.Launch(pullCapacity, _launchDirection, projectileController.GetLaunchPower());
                            launched = true;
                        }
                        else
                        {
                            _projectile.ResetRotation();
                            pullCapacity = 0;
                            centerAnchor.localPosition = centerAnchor.localPosition.WithZ(3.68f);
                            _projectileTrans.position = _projectileStartPos;
                            elapsed = 50f;
                        }
                    }
                    else
                    {
                        // Only pull while we are still expanding outward
                        launcherBrain.Pulling(_launchDirection);
                    }
                }

                // Store current T as previous for the next frame's comparison
                prevElasticT = elasticT;

                yield return null;
            }

            // Safety: If the frame rate was weird and we never caught the peak, launch at the end
            if (!launched)
            {
                if (launchCriteriaAchieved)
                {
                    launcherBrain.Launch(pullCapacity, _launchDirection, projectileController.GetLaunchPower());
                }
            }

            if (launchCriteriaAchieved)
            {
                launched = true;
            }

            if (launched)
            {
                centerAnchor.position = restTargetPos;
            }
            else
            {
                centerAnchor.localPosition = centerAnchor.localPosition.WithZ(3.68f);
                _projectileTrans.position = _projectileStartPos;
            }
            _launchRoutine = null;
            pullCapacity = 0f;
            yield return new WaitForSeconds(1f);
            if (launched)
            {
                OnLaunchFinished?.Invoke();
            }
        }

        public UnityEvent OnLaunchFinished;
        /// <summary>
        /// Returns a multiplier for LerpUnclamped.
        /// t=0 returns 0.
        /// t=1 returns 1.
        /// </summary>
        private float CalculateElasticOutFactor(float t)
        {
            if (t == 0) return 0;
            if (t >= 1) return 1; // You can remove this if you want the wobble to continue past t=1

            float p = 0.3f; // Period: smaller = more frantic wobble

            // Standard EaseOutElastic formula normalized for 0-1 range
            return Mathf.Pow(2, -10 * t) * Mathf.Sin((t - p / 4) * (2 * Mathf.PI) / p) + 1;
        }

        // private void OnDrawGizmos()
        // {
        //     // if (launcher == null || launchPoint == null) return;
        //
        //     Gizmos.color = Color.red;
        //     Gizmos.DrawSphere(centerAnchor.position, 1.5f);
        //     Gizmos.color = Color.yellow;
        //     Gizmos.DrawSphere(centerAnchor.position, 3f);
        //     currentDistance = Vector3.Distance(centerAnchor.position, centerAnchor.position);
        // }
    }
}