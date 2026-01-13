using System;
using System.Collections;
using _01_Scripts.Gameplay;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.TextSwitchers;
using BasicTools.Switchers.TextSwitchers;
//using GameSystems.RewardSystem;
using GameSystems.SlingShot;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace GameSystems.DistanceCalculations
{
    public class DistanceCalculator : MonoBehaviour
    {
        [SerializeField] private GameObject distanceMarkerPrefab;
        [SerializeField] private GameObject previousRecordMark;
        [SerializeField] private Transform player;
        [SerializeField] private SlingshotController sling;
        [SerializeField]private bool calculatingTheDistance;
        [SerializeField] private float currentDistance;
        [SerializeField] private float highestDistance;
        [SerializeField] private DataCenter dataCenter;
        [SerializeField] private TMP_Text newDistanceRecordObject;
        //[SerializeField] private RewardManager rewardManager;
        [SerializeField] private GameObject previousRecord;
        private void OnEnable()
        {
            sling.OnLaunched += StartCalculation;
            player = sling.GetPlayer;
            sling.OnFinished += HandleFinished;
            if (dataCenter.GetFloatResource(DataValueTypes.DistanceRecord, out DataValue<float> result) && result.Value > 10f)
            {
                SetRecord();
            }
            else
            {
                StartCoroutine(AwaitDataCenterInitialization());
            }
        }

        private void OnDisable()
        {
            sling.OnLaunched -= StartCalculation;
        }

        private void SetRecord()
        {
            if (dataCenter.GetFloatResource(DataValueTypes.DistanceRecord, out DataValue<float> result))
            {
                if (previousRecord != null)
                {
                    Destroy(previousRecord);
                }
                highestDistance = result.Value;
                if (dataCenter.GetVector3Resource(DataValueTypes.RecordPosition, out DataValue<Vector3> lastPosition))
                {
                    previousRecord = Instantiate(previousRecordMark, lastPosition.Value, Quaternion.identity);
                }
            }
        }
        IEnumerator AwaitDataCenterInitialization()
        {
            DataValue<float> result;
            while (!dataCenter.GetFloatResource(DataValueTypes.DistanceRecord, out result))
            {
                yield return null;
            }
            highestDistance = result.Value;
            if (TextValueSwitcher.Instance != null)
            {
                TextValueSwitcher.Instance.OnRequestUpdate += OnRequestUpdate;
            }
        }

        private void OnRequestUpdate(DataValueTypes dt)
        {
            if (dt == DataValueTypes.DistanceInGame)
            {
                TextValueSwitcher.Instance.UpdateValue(DataValueTypes.DistanceInGame, currentDistance.ToString("f0"));
            }
        }
        private void StartCalculation()
        {
            calculatingTheDistance = true;
        }

        private void LateUpdate()
        {
            if (calculatingTheDistance)
            {
                HandleCalculation();
            }
        }

        private void HandleFinished()
        {
            calculatingTheDistance = false;
            Instantiate(distanceMarkerPrefab, player.transform.position, Quaternion.identity);
            //rewardManager.DistanceAchieved(currentDistance);
            if (currentDistance > highestDistance)
            {
                DDBDbug.Log($"Distance - New HighScore : {currentDistance}");
                highestDistance = currentDistance;
                newDistanceRecordObject.enabled = true;
                dataCenter.SetFloatResource(DataValueTypes.DistanceRecord, highestDistance);
                dataCenter.SetVector3Resource(DataValueTypes.RecordPosition, player.transform.position);
                SetRecord();
                return;
            }
            DDBDbug.Log($"Distance : {currentDistance}");
        }
        private void HandleCalculation()
        {
            currentDistance = (player.transform.position.z - sling.transform.position.z) * 0.5f;
            if (TextValueSwitcher.Instance != null)
            {
                TextValueSwitcher.Instance.UpdateValue(DataValueTypes.DistanceInGame, currentDistance.ToString("f0"));
            }
        }
    }
}
