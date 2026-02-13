using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class PhysicsMaterialChecker : MonoBehaviour
{
    [System.Serializable]
    public class LayerGroup
    {
        public LayerMask layerMask;
        public PhysicMaterial physicMaterialToUse;
        public List<GameObject> objects = new List<GameObject>();
    }

    [SerializeField] private List<LayerGroup> layerGroups = new List<LayerGroup>();

    [Button]
    public void Collect()
    {
        // Clear previous results
        foreach (var group in layerGroups)
        {
            group.objects.Clear();
        }

        // Get all root objects in hierarchy order
        var rootObjects = gameObject.scene.GetRootGameObjects();

        foreach (var root in rootObjects)
        {
            TraverseHierarchy(root.transform);
        }

        Debug.Log("Collider collection complete.");
    }

    private void TraverseHierarchy(Transform current)
    {
        if (!current.gameObject.activeSelf) return;
        
        var collider = current.GetComponent<Collider>();

        if (collider != null)
        {
            int layer = current.gameObject.layer;

            foreach (var group in layerGroups)
            {
                if (current.gameObject.layer.IsInMask(group.layerMask))
                {
                    if (collider.sharedMaterial == null || collider.sharedMaterial != group.physicMaterialToUse)
                    {
                        group.objects.Add(current.gameObject);
                        break;
                    }
                }
            }
        }

        // Traverse children in hierarchy order
        for (int i = 0; i < current.childCount; i++)
        {
            TraverseHierarchy(current.GetChild(i));
        }
    }
}
