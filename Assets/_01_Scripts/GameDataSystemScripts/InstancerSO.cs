using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "InstancerSO", menuName = "Other/InstancerSO")]
    public class InstancerSO : ScriptableObject
    {
        public void SpawnPrefabWorldPos(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            Instantiate(prefab, pos, rot, parent);
        }
        
        public void SpawnPrefabLocalPos(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            Transform spawnedObj = Instantiate(prefab).transform;
            spawnedObj.SetParent(parent, false);
            spawnedObj.localPosition = pos;
            spawnedObj.rotation = rot;
        }

        public void DestroyObject(GameObject obj, float delay)
        {
            DOVirtual.DelayedCall(delay, () => Destroy(obj));
        }
    }
}