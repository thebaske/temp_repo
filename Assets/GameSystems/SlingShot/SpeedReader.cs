using System;
using System.Collections;
using System.Collections.Generic;
using BasicCore.BasicTools.DataCenter;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems.SlingShot;
using UnityEngine;

public class SpeedReader : MonoBehaviour
{
    [SerializeField] private VelocityHeightPredictor velocityHeight;
    [SerializeField] private Rigidbody projectile;
    [SerializeField] private float speed;
    [SerializeField] private DataCenter dCenter;
    private void OnEnable()
    {
        InjectorMaster.GetDependency<DataManager>(InjectDataCenter);
    }

    private void InjectDataCenter(DataManager obj)
    {
        dCenter = obj.GetDataCenter();
    }

    private void LateUpdate()
    {
        if (dCenter != null)
        {
            dCenter.SetFloatResource(DataValueTypes.CurrentSpeed, (int)velocityHeight.VelocityCapacity());
        }
    }
}
