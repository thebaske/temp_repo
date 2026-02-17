using System;
using UnityEngine;

namespace GameSystems
{
    public class OnEnableSetRotation : MonoBehaviour
    {
        [SerializeField] private Vector3 newRotation;

        private void OnEnable()
        {
            transform.localRotation = Quaternion.Euler(newRotation);
        }
    }
}
