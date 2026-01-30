using System;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace GameSystems.LevelBoundingBox
{
    public class FinishLine : MonoBehaviour
    {
        private void OnEnable()
        {
            InjectorMaster.CreateDependency(this);
        }
    }
}
