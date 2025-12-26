using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

public class Test : MonoBehaviour
{
    [Button]
    void LogShadowCasters()
    {
        MeshRenderer[] renderers = FindObjectsOfType<MeshRenderer>(true); // true = include inactive

        foreach (var renderer in renderers)
        {
            if (renderer.shadowCastingMode != ShadowCastingMode.Off)
            {
                Debug.Log(renderer.gameObject.name, renderer.gameObject);
            }
        }
    }
}
