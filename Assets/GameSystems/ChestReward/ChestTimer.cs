using System;
using System.Collections;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.ValueSetters;
using BasicTools;
using BasicTools.InjectorMaster; // Needed for Coroutines
using Cinemachine;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Random = UnityEngine.Random;


namespace GameSystems.ChestReward
{
    public class ChestTimer : MonoBehaviour
    {
        public UnityEvent OnChestOppened;
        [Header("Settings")] 
        [SerializeField] private RewardSpawnSettingsSo chestCoinReward;
        [SerializeField] private float chestIntervalDuration = 900f; // 15 minutes in seconds
        [SerializeField] private CinemachineVirtualCamera chestCamera;
        [SerializeField] private GameObject chestButtonUI; // Drag your button here
        [SerializeField] private Camera mainCam;
        [SerializeField] private GameObject canvasChest;
        [SerializeField] private GameObject tapToOpen;
        [SerializeField] private GameObject hideUI;
        [SerializeField] private GameObject trippleIt;
        private Animator chestAnimation; // assigned at runtime to the currently active chest's animator
        [SerializeField] private GameObject enableNotifications;
        [SerializeField] private DataCenter dataCenter;
        [SerializeField] private bool useAds;
        [SerializeField] private ulong initialRewardGiven;
        [SerializeField] private GraphicRaycaster graphicRaycaster;
        [SerializeField] private Animator[] ChestsPerLevel;
        [SerializeField] private Animator[] ChestsPerTasks;
        [SerializeField] private string defaultText = "OPEN";
        [SerializeField] private TMP_ValueSetter rewardGiven; 
        [SerializeField] private TMP_Text buttonText;
        [SerializeField] private GameObject lockedCover;
        [SerializeField] private float chestRewardMultiplier;
        [SerializeField] private CoinUiTarget coinUiTarget;
        [SerializeField] private GameObject renderCam;
        [SerializeField] private Button chestButtonItself;
        [SerializeField] private CoinTosser coinParticles;
        // Key for saving data to PlayerPrefs
        private const string ChestSaveKey = "Chest_LastOpened_Ticks";
        private PlayFlowManagement playFlow;
        private RewardSpawner _rewardSpawner;
        private HapticCaller.RapidHapticHandle _chestOpenRapidHapticHandle;
        
        private void OnEnable()
        {
            if(chestButtonUI != null) chestButtonUI.SetActive(false);
            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<DataManager>(InjectDataManager);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
            InjectorMaster.GetDependency<RewardSpawner>(spawner => _rewardSpawner = spawner);
            StartCoroutine(AwaitReference());
        }

        IEnumerator AwaitReference()
        {
            while (LevelLoaderManager.Instance == null)
            {
                yield return null;
            }
            ActivateAppropriateChest(LevelLoaderManager.Instance.CurrentLevel);
        }
        [SerializeField] private int testChestLevel;
        [Button("TestLevel")]
        private void TestChestLoop()
        {
            ActivateAppropriateChest(testChestLevel);
        }
        private void ActivateAppropriateChest(int level)
        {
            ActivateChest(level, ChestsPerLevel);
        }
        
        // Deactivates the parent GameObject of every chest animator (level + task), then
        // activates the parent of the animator at the level index and tracks it as the
        // active chest so the open flow drives the right animator. Level <= 1 uses index 0.
        private void ActivateChest(int level, Animator[] chests)
        {
            if (chests == null || chests.Length == 0) return;

            DeactivateAllChests();

            int index = level > 1 ? (int)Mathf.Repeat(level - 1, chests.Length) : 0;
            chestAnimation = chests[index];
            chestAnimation.transform.parent.gameObject.SetActive(true);
        }

        private void DeactivateAllChests()
        {
            SetChestParentsActive(ChestsPerLevel, false);
            SetChestParentsActive(ChestsPerTasks, false);
        }

        private void SetChestParentsActive(Animator[] chests, bool value)
        {
            if (chests == null) return;
            for (int i = 0; i < chests.Length; i++)
            {
                if (chests[i] != null)
                    chests[i].transform.parent.gameObject.SetActive(value);
            }
        }
        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            playFlow = obj;
            playFlow.OnPlayStateChanged += PlayStateChangedHandler;
        }

        private void PlayStateChangedHandler(PlayState ps)
        {
            if (ps != PlayState.PrePlay)
            {
                if(chestButtonUI != null) chestButtonUI.SetActive(false);
            }
            else
            {
                if(chestButtonUI != null) chestButtonUI.SetActive(true);
            }
        }
        private void InjectDataManager(DataManager obj)
        {
            //dataCenter = obj.GetDataCenter();
            StartChestCycle();
        }

        private void StartChestCycle()
        {
            if (CheckChestTimer(out float remainingTime))
            {
                ShowChestButton();
            }
            else
            {
                Debug.Log($"Chest on cooldown. Remaining: {remainingTime} seconds.");
                // Use a Coroutine for the wait so we don't block the main thread
                // and it's cleaner than Invoke for long durations
                lockedCover.SetActive(true);
                StartCoroutine(WaitLoop(remainingTime));
            }
        }

        private IEnumerator WaitLoop(float seconds)
        {
            float counter = seconds;
            //graphicRaycaster.enabled = false;

            while (counter > 0 || playFlow.CurrentPlayState != PlayState.PrePlay)
            {
                chestButtonItself.interactable = false;
                // Clamp counter to 0 so it doesn't show negative numbers
                float displayTime = Mathf.Max(0, counter);
        
                int minutes = Mathf.FloorToInt(displayTime / 60);
                int secondsRemainder = Mathf.FloorToInt(displayTime % 60);

                // Format as 00:00
                buttonText.text = $"{minutes:00}:{secondsRemainder:00}";
                
                counter -= Time.deltaTime;
                yield return null;
            }
            chestButtonItself.interactable = true;
            //graphicRaycaster.enabled = true;
            buttonText.text = "OPEN";
            lockedCover.SetActive(false);
            ShowChestButton();
        }
        private void ShowChestButton()
        {
            if(chestButtonUI != null)
                chestButtonUI.SetActive(true);
            
            //graphicRaycaster.enabled = true;
            chestButtonItself.interactable = true;
            Debug.Log("Chest is ready to open!");
        }

        private bool CheckChestTimer(out float remainingSeconds)
        {
            // 1. Load the last saved time (as a long integer of Ticks)
            // If no key exists, default to 0 (meaning it was never opened or very long ago)
            string lastTimeStr = PlayerPrefs.GetString(ChestSaveKey, string.Empty);

            // If we have no save data, the chest is ready immediately
            if (string.IsNullOrEmpty(lastTimeStr))
            {
                remainingSeconds = 0;
                return true;
            }

            long lastTicks = long.Parse(lastTimeStr);
            DateTime lastOpenedTime = new DateTime(lastTicks);

            // 2. Calculate the difference
            TimeSpan timeSinceLastOpen = DateTime.Now - lastOpenedTime;

            // 3. Check if interval has passed
            if (timeSinceLastOpen.TotalSeconds >= chestIntervalDuration)
            {
                remainingSeconds = 0;
                return true;
            }
            else
            {
                remainingSeconds = (float)(chestIntervalDuration - timeSinceLastOpen.TotalSeconds);
                return false;
            }
        }

        [Button("OpenRW")]
        private void OpenChesDailyRWDebug()
        {
            
            OpenChestDailyRW(Random.Range(0, ChestsPerTasks.Length), Random.Range(99, 19999));
        }

        private struct RewardAndLevel
        {
            public int ChestLevel;
            public int AmountOfMoney;

            public RewardAndLevel(int l, int m)
            {
                ChestLevel = l;
                AmountOfMoney = m;
            }    
        }

        private RewardAndLevel rewardAndLeve;
        private bool dailyOpen;
        public void OpenChestDailyRW(int chestLevel, int amountOfMoney)
        {
            dailyOpen = true;
            
            rewardAndLeve = new RewardAndLevel(chestLevel,amountOfMoney);
            GoToChest(true);
            // Deactivate every chest, then show only the task chest that corresponds to
            // the given level (same activation logic as ActivateAppropriateChest, but
            // driven by the ChestsPerTasks array).
            
        }

        private void DailyOpen()
        {
            HapticCaller.Instance.PlayLightHaptic();

            // Same open process as the default chest, minus the timer (ResetTimer)
            // and the cooldown wait loop (StartChestCycle). Reward is the fixed amount.
            GiveReward((ulong)rewardAndLeve.AmountOfMoney);
            tapToOpen.SetActive(false);
            DDBDbug.LogHigh($"Wait fixed time to show tripple it or wait animation to end...");

            // Hide the button again
            if(chestButtonUI != null) chestButtonUI.SetActive(false);

            chestAnimation.SetBool("Open", true);

            // Delay for animation to start
            DOVirtual.DelayedCall(2f, () =>
            {
                _chestOpenRapidHapticHandle = HapticCaller.Instance.PlayRapidHaptic(HapticCaller.HapticType.Light, 0.1f);
                SoundManager.Instance.PlayChestOpenCoinsSfx();
            }, false);
            dailyOpen = false;
        }
        // Call this via your UI Button OnClick event
        public void OpenChest()
        {
            if (dailyOpen)
            {
                DailyOpen();
                return;
            }
            
            HapticCaller.Instance.PlayLightHaptic();
            
            ResetTimer();
            GiveReward();
            tapToOpen.SetActive(false);
            DDBDbug.LogHigh($"Wait fixed time to show tripple it or wait animation to end...");
            
            // Hide the button again and restart the cycle
            if(chestButtonUI != null) chestButtonUI.SetActive(false);

            chestAnimation.SetBool("Open", true);
            StartChestCycle();
            //RewardSpawner.Instance.SpawnDefaultCoinReward(transform.position);

            // Delay for animation to start
            DOVirtual.DelayedCall(2f, () =>
            {
                _chestOpenRapidHapticHandle = HapticCaller.Instance.PlayRapidHaptic(HapticCaller.HapticType.Light, 0.1f);
                SoundManager.Instance.PlayChestOpenCoinsSfx();
            }, false);
            
            _01_Scripts.Managers.Analytics.Instance.CallChestOpened();
        }

        public void SpawnReward()
        {
            //_rewardSpawner.SpawnCoinReward(transform.position, chestCoinReward);
            coinParticles.StartTossing();
            Invoke(nameof(ShowTrippleIt), 2f);
        }
        
        private void ShowTrippleIt()
        {
            DDBDbug.LogCritical($"If add is available show tripple it, else show notification window");
            rewardGiven.SetValue(BTools.NumberFormat(initialRewardGiven, initialRewardGiven < 1000 ? 0 : 1));
            trippleIt.SetActive(true);
            
            HapticCaller.Instance.StopRapidHaptic(_chestOpenRapidHapticHandle);
            _chestOpenRapidHapticHandle = null;
        }
        
        public void TrippleItHandler()
        {
            DDBDbug.LogHigh($"Trippled reward = {initialRewardGiven * 3}");
            trippleIt.SetActive(false);
            Bank.Instance.AddMoney(initialRewardGiven * 2);
            Invoke(nameof(ShowNotification), 1f);
        }

        public void ShowNotification()
        {
            HapticCaller.Instance.PlayLightHaptic();
            
            ExitChestView();
            trippleIt.SetActive(false);
            Vector3 screenPosOfUI = coinUiTarget.GetCoinUiTarget().position;
            screenPosOfUI.z = 10f;
            //_rewardSpawner.MoveAllSpawnedCoins(Camera.main.ScreenToWorldPoint(screenPosOfUI));
            DOVirtual.DelayedCall(2f, () =>
            {
                chestAnimation.SetBool("Open", false);
                coinParticles.CleanCoins();
                //chestAnimation.SetBool("Close", true);
            }, false);
            //enableNotifications.SetActive(true);
        }

        public void EnableNotification()
        {
            ExitChestView();
        }
        private void GiveReward()
        {
            GiveReward(CalculateReward());
        }

        private void GiveReward(ulong amount)
        {
            initialRewardGiven = amount;
            //dataCenter.SetIntResource(DataValueTypes.RewardGiven, initialRewardGiven);
            Bank.Instance.AddMoney(initialRewardGiven);
            Debug.Log($"You got {initialRewardGiven} coins!");

            // Add logic here to add coins to player inventory
        }

        private ulong CalculateReward()
        {
            // You can add randomization logic here
            UpgradeProgress slingshot = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Slingshot);
            UpgradeProgress glider = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Glider);
            UpgradeProgress incom = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Income);
            UpgradeProgress board = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Board);
            ulong total = slingshot.CurrentPrice + glider.CurrentPrice + incom.CurrentPrice + board.CurrentPrice;
            return (total / 4) * (ulong)chestRewardMultiplier;
        }

        private void ResetTimer()
        {
            // Save the current time as Ticks (converts date to a long number)
            // We save as String to avoid precision loss in older Unity PlayerPrefs versions
            PlayerPrefs.SetString(ChestSaveKey, DateTime.Now.Ticks.ToString());
            PlayerPrefs.Save();
        }

        public void GoToChest(bool daily = false)
        {
            if (!daily)
            {
                ActivateAppropriateChest(LevelLoaderManager.Instance.CurrentLevel);
            }
            else
            {
                ActivateChest(rewardAndLeve.ChestLevel, ChestsPerTasks);
            }
            if (chestCamera.gameObject != null)
            {
                HapticCaller.Instance.PlayLightHaptic();
                
                hideUI.SetActive(false);
                //renderCam.SetActive(true);
                //canvasChest.SetActive(true);
                chestButtonUI.SetActive(false);
                chestCamera.Priority = 100;
                StartCoroutine(TrackMainCamTransition());
            }
                
        }

        IEnumerator TrackMainCamTransition()
        {
            
            while (Vector3.Distance(mainCam.transform.position,chestCamera.transform.position) > 0.5f)
            {
                yield return null;
            }
            tapToOpen.SetActive(true);
        }
        public void ExitChestView()
        {
           
            chestCamera.Priority = 0;
            //renderCam.SetActive(false);
            hideUI.SetActive(true);
            enableNotifications.SetActive(false);
            
            if(chestButtonUI != null)
                chestButtonUI.SetActive(true);
        }
    }
}