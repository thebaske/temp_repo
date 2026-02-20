using System.Collections;
using System.Collections.Generic;
using BasicCore.Initialization.InitializationModule;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace BasicCore.InjectModule.InitiMaster
{
    public class Initializer : MonoBehaviour
    {
        private List<InitMono> initializationObjects = new List<InitMono>();
        private bool initializing = false;
        [SerializeField] private int initProgression = 0;
        [SerializeField] private int maxInit = 0;
        private static bool initialized = false;
        private static string currentInitializerName;
        public static string GetCurrentInitializer() => currentInitializerName;
        public static bool Initialized => initialized;

        public int GetmaxObjects => initializationObjects.Count;
        public int currentObjectIndex;

        // Timeout and retry configuration
        private const float INIT_TIMEOUT_SECONDS = 5f;
        private const int MAX_RETRIES = 5;
        private const float WAIT_FOR_REGISTRATION_TIMEOUT = 5f;
        
        // Track failed initializations for retry
        private List<FailedInitAttempt> failedInitializations = new List<FailedInitAttempt>();

        private void Awake()
        {
            initialized = false;
            InjectorMaster.CreateDependency(this);
        }

        public int GetProgress => initProgression;

        public int MaxInit => maxInit;

        // Method to set the maxInit value based on total count (preferred)
        public void SetMaxCount(int count)
        {
            maxInit = count;
            Debug.Log($"Initializer _ Max Count set to {maxInit}");
        }

        // Backwards compatibility: old API name
        public void SetMaxTier(int maxTier)
        {
            // Treat provided value as a count when called from old window code
            SetMaxCount(maxTier);
        }

        public void RegisterInitObject(InitMono initObject)
        {
            if (!initializationObjects.Contains(initObject))
            {
                //Debug.Log($"Initializer _ Register object {initObject.gameObject.name}");
                initializationObjects.Add(initObject);
                // list order is dictated externally by the editor window; keep current order
                initializationObjects.Sort((a, b) => a.OrderId.CompareTo(b.OrderId)); // ensure order by OrderId as a safety

                // If not already initializing, start the initialization process
                if (!initializing)
                {
                    StartCoroutine(InitializationWorker());
                }
            }
        }

        public void DeregisterInitObject(InitMono initObj)
        {
            if (initializationObjects.Contains(initObj))
            {
                initializationObjects.Remove(initObj);
            }
        }

        private IEnumerator InitializationWorker()
        {
            initializing = true;
            initialized = false;
            failedInitializations.Clear();
            
            // Phase 1: Initialize all objects in order with timeout protection
            while (true)
            {
                // if we've progressed through all currently registered objects, move to retry phase
                if (initProgression >= initializationObjects.Count)
                {
                    break;
                }

                // find the object whose OrderId matches the current progression index
                InitMono target = null;
                float waitStartTime = Time.realtimeSinceStartup;
                
                while (target == null)
                {
                    for (int j = 0; j < initializationObjects.Count; j++)
                    {
                        var o = initializationObjects[j];
                        if (o != null && o.OrderId == initProgression)
                        {
                            target = o;
                            break;
                        }
                    }

                    // if not found yet (maybe not registered), wait a frame and retry
                    if (target == null)
                    {
                        // Check if we've been waiting too long for registration
                        if (Time.realtimeSinceStartup - waitStartTime > WAIT_FOR_REGISTRATION_TIMEOUT)
                        {
                            Debug.LogWarning($"Initializer _ Timeout waiting for object with OrderId {initProgression} to register. Skipping to next.");
                            initProgression++;
                            break; // Break inner loop to check next progression
                        }
                        
                        yield return null;
                        continue;
                    }
                }

                // If we skipped due to timeout, continue to next iteration
                if (target == null)
                {
                    continue;
                }

                // Attempt to initialize the target with timeout protection
                bool initSuccess = false;
                string failureReason = "";
                
                yield return InitializeWithTimeout(target, (success, reason) =>
                {
                    initSuccess = success;
                    failureReason = reason;
                });

                if (initSuccess)
                {
                    currentObjectIndex = initProgression;
                    Debug.Log($"Initializer _ Initialized Index {initProgression} Object {target.gameObject.name}");
                    currentInitializerName = $"Setting up {target.gameObject.name}...";
                }
                else
                {
                    // Track failed initialization for retry
                    failedInitializations.Add(new FailedInitAttempt
                    {
                        Target = target,
                        OrderId = initProgression,
                        AttemptCount = 1,
                        LastFailureReason = failureReason
                    });
                    
                    Debug.LogWarning($"Initializer _ Failed to initialize Index {initProgression} Object {target.gameObject.name}. Reason: {failureReason}. Will retry later.");
                }

                initProgression++;
                yield return null;
            }

            // Phase 2: Retry failed initializations
            if (failedInitializations.Count > 0)
            {
                Debug.Log($"Initializer _ Starting retry phase for {failedInitializations.Count} failed initializations...");
                yield return RetryFailedInitializations();
            }

            // Phase 3: Final status report
            if (failedInitializations.Count > 0)
            {
                Debug.LogError($"Initializer _ Completed with {failedInitializations.Count} objects that failed to initialize after {MAX_RETRIES} retries:");
                foreach (var failed in failedInitializations)
                {
                    Debug.LogError($"  - OrderId {failed.OrderId}: {failed.Target.gameObject.name} (Reason: {failed.LastFailureReason})");
                }
            }
            else
            {
                Debug.Log($"Initializer _ All {initializationObjects.Count} objects initialized successfully!");
            }

            initialized = true;
            initializing = false;
            yield return null;
        }

        private IEnumerator InitializeWithTimeout(InitMono target, System.Action<bool, string> callback)
        {
            bool completed = false;
            bool timedOut = false;
            string failureReason = "";
            
            float startTime = Time.realtimeSinceStartup;
            
            // Start the initialization coroutine
            Coroutine initCoroutine = StartCoroutine(RunInitialization(target, () => completed = true));
            
            // Wait for completion or timeout
            while (!completed)
            {
                if (Time.realtimeSinceStartup - startTime > INIT_TIMEOUT_SECONDS)
                {
                    timedOut = true;
                    failureReason = $"Timeout after {INIT_TIMEOUT_SECONDS}s";
                    
                    // Stop the hung coroutine
                    if (initCoroutine != null)
                    {
                        StopCoroutine(initCoroutine);
                    }
                    
                    break;
                }
                
                yield return null;
            }

            // Check if initialization actually succeeded
            if (!timedOut && completed)
            {
                // Verify the object reports itself as initialized
                if (target.IsInitialized)
                {
                    callback(true, "");
                }
                else
                {
                    callback(false, "Initialize() completed but IsInitialized is false");
                }
            }
            else
            {
                callback(false, failureReason);
            }
        }

        private IEnumerator RunInitialization(InitMono target, System.Action onComplete)
        {
            yield return target.Initialize();
            onComplete?.Invoke();
        }

        private IEnumerator RetryFailedInitializations()
        {
            List<FailedInitAttempt> stillFailing = new List<FailedInitAttempt>();
            
            for (int retry = 0; retry < MAX_RETRIES; retry++)
            {
                if (failedInitializations.Count == 0)
                {
                    break; // All succeeded
                }

                Debug.Log($"Initializer _ Retry attempt {retry + 1}/{MAX_RETRIES} for {failedInitializations.Count} failed objects...");
                stillFailing.Clear();

                foreach (var failed in failedInitializations)
                {
                    if (failed.Target == null)
                    {
                        Debug.LogWarning($"Initializer _ Skipping retry for OrderId {failed.OrderId} - target object was destroyed");
                        continue;
                    }

                    // Skip if already initialized (might have been initialized by another system)
                    if (failed.Target.IsInitialized)
                    {
                        Debug.Log($"Initializer _ OrderId {failed.OrderId} ({failed.Target.gameObject.name}) is now initialized. Skipping retry.");
                        continue;
                    }

                    bool initSuccess = false;
                    string failureReason = "";
                    
                    yield return InitializeWithTimeout(failed.Target, (success, reason) =>
                    {
                        initSuccess = success;
                        failureReason = reason;
                    });

                    if (initSuccess)
                    {
                        Debug.Log($"Initializer _ Retry successful for OrderId {failed.OrderId} ({failed.Target.gameObject.name}) on attempt {failed.AttemptCount + 1}");
                    }
                    else
                    {
                        failed.AttemptCount++;
                        failed.LastFailureReason = failureReason;
                        stillFailing.Add(failed);
                        Debug.LogWarning($"Initializer _ Retry {failed.AttemptCount} failed for OrderId {failed.OrderId} ({failed.Target.gameObject.name}). Reason: {failureReason}");
                    }

                    yield return null;
                }

                // Update the failed list with objects that are still failing
                failedInitializations = new List<FailedInitAttempt>(stillFailing);

                if (failedInitializations.Count == 0)
                {
                    Debug.Log($"Initializer _ All failed objects successfully initialized on retry attempt {retry + 1}!");
                    break;
                }

                // Wait a bit before next retry attempt
                yield return new WaitForSeconds(0.5f);
            }
        }

        // No longer used in list-order mode; kept for compatibility
        public bool ShouldIncreaseTier()
        {
            return true;
        }

        // This method returns true if there are any uninitialized InitMono objects
        private bool HasUninitializedMembers()
        {
            foreach (var obj in initializationObjects)
            {
                if (!obj.IsInitialized)
                {
                    return true;
                }
            }
            return false;
        }

        // Helper class to track failed initialization attempts
        private class FailedInitAttempt
        {
            public InitMono Target;
            public int OrderId;
            public int AttemptCount;
            public string LastFailureReason;
        }
    }
}
