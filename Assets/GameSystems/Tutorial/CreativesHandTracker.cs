using System;
using System.Collections;
using System.Collections.Generic;
using BasicTools;
using UnityEngine;

namespace Gamesystems.Tutorial
{
    public class CreativesHandTracker : MonoBehaviour
    {
        [SerializeField] private Transform hand;
        [SerializeField] private Transform handRotor;
        [SerializeField] private float xTouchAngle, xFreeAngle;
        [SerializeField] private LayerMask layer;
        [SerializeField] private Camera cam;
        private void Update()
        {
            // Ray hit = cam.ScreenPointToRay(Input.mousePosition);
            // if (Physics.Raycast(hit, out RaycastHit hitInfo, 150f, layer))
            // {
            //     hand.position = hitInfo.point;
            // }
            //
            // if (InputHelper.IsTouching)
            // {
            //     handRotor.localRotation = Quaternion.Lerp(handRotor.localRotation, Quaternion.Euler(new Vector3(xTouchAngle, 270f, 0f)), Time.deltaTime * 16f);
            // }
            // else
            // {
            //     handRotor.localRotation = Quaternion.Lerp(handRotor.localRotation, Quaternion.Euler(new Vector3(xFreeAngle, 270f, 0f)), Time.deltaTime * 16f);
            // }
        }
    }
}
