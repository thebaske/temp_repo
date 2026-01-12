using UnityEngine;

namespace BasicTools.BasicBezier
{
    [System.Serializable]
    public class BezierPointData
    {
        public Transform anchor;
        public Vector3 tangentIn = Vector3.back * 2f;  // Relative to anchor
        public Vector3 tangentOut = Vector3.forward * 2f;
        public HandleType handleType = HandleType.Aligned;
        
        public enum HandleType { Free, Aligned, Mirrored }
    }
}
