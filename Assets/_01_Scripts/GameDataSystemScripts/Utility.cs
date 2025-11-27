using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    public static class Utility
    {
        private static readonly int SColor = Shader.PropertyToID("_SColor");

        private static CultureInfo _dotCulture;

        public static CultureInfo GetDotCulture()
        {
            if (_dotCulture == null)
            {
                _dotCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
                _dotCulture.NumberFormat.NumberGroupSeparator = ".";
            }
            
            return _dotCulture;
        }
        
        // Remap values	
        public static float Remap (float value, float oldFrom, float oldTo, float newFrom, float newTo)
        {
            return (value - oldFrom) / (oldTo - oldFrom) * (newTo - newFrom) + newFrom;
        }
    
        public static bool IsInMask(this int layer, LayerMask mask)
        {
            return ((1 << layer) & mask.value) != 0;
        }
    
        public static void Shuffle<T>(IList<T> ts)
        {
            var count = ts.Count;
            var last = count - 1;
            for (var i = 0; i < last; ++i)
            {
                var r = UnityEngine.Random.Range(i, count);
                (ts[i], ts[r]) = (ts[r], ts[i]);
            }
        }
    
        // This returns a negative number if B is left of A, positive if right of A, or 0 if they are perfectly aligned.
        public static float AngleDir(Vector2 A, Vector2 B)
        {
            return -A.x * B.y + A.y * B.x;
        }

        public static IEnumerator RotateToWithFixedTimeCoroutine (Transform target, Vector3 targetRot, float time)
        {
            Quaternion startingRotation = target.rotation;
            Quaternion targetRotation = Quaternion.Euler(targetRot);
        
            float elapsedTime = 0;
         
            while (elapsedTime < time)
            {
                target.rotation = Quaternion.Slerp(startingRotation, targetRotation,  (elapsedTime / time)  );
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            target.rotation = targetRotation;
        }
    
        public static float CalculatePercentage(float percent, float ofNumber)
        {
            return percent / 100f * ofNumber;
        }
        
        public static void MatchForwardVectorOfTarget(Transform transToRotate, Transform targetObject, float rotationDuration)
        {
            // Calculate the rotation required to match the forward vector
            Quaternion targetRotation = Quaternion.LookRotation(targetObject.forward, Vector3.up);

            transToRotate.DORotateQuaternion(targetRotation, rotationDuration).SetEase(Ease.Linear);
        }
    }
}
