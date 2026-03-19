using System;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class BestDistanceMeshStrip : MonoBehaviour, ISaveData
    {
        public float width;
        public float thickness;
        public int segments;
        public float surfaceOffset;
        public LayerMask groundMask;
        public bool drawVertical = true;
        
        private Mesh _mesh;

        private float _lastZ;

        private void Awake()
        {
            LoadData();

            _mesh = new Mesh();
            _mesh.name = "Best Distance Strip";
            GetComponent<MeshFilter>().mesh = _mesh;
        }

        public void ResetData()
        {
            ES3.DeleteKey($"{transform.name}_lastZ");
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            Projectile.Instance.OnCrashStopped += OnCrashStopped;
            GameManager.Instance.OnLevelWon += OnLevelWon;
        
            Rebuild();
        }

        private void OnLevelWon()
        {
            _lastZ = -1000f;
            ResetData();
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashStopped -= OnCrashStopped;
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnCrashStopped()
        {
            float projectileRagdollZ = Projectile.Instance.GetRagdollRoot().transform.position.z;
        
            if (projectileRagdollZ > _lastZ)
                _lastZ = projectileRagdollZ;
        }

        [Button]
        private void Rebuild()
        {
            Vector3[] verts = new Vector3[(segments + 1) * 2];
            Vector2[] uvs = new Vector2[verts.Length];
            int[] tris = new int[segments * 6];

            float z = _lastZ;
            float halfWidth = width * 0.5f;

            Vector3 lastSurfacePoint = Vector3.zero;
            Vector3 lastNormal = Vector3.up;
            Vector3 surfaceNormal;
            bool hasLast = false;

            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float x = Mathf.Lerp(-halfWidth, halfWidth, t);

                Vector3 rayPos = new Vector3(x, 1000f, z);

                Vector3 surfacePoint;

                if (Physics.Raycast(rayPos, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundMask))
                {
                    surfaceNormal = hit.normal.normalized;
                    surfacePoint = hit.point + surfaceNormal * surfaceOffset;

                    lastSurfacePoint = surfacePoint;
                    lastNormal = surfaceNormal;
                    hasLast = true;
                }
                else if (hasLast)
                {
                    // Prevent snapping / stretching
                    surfacePoint = lastSurfacePoint;
                    surfaceNormal = lastNormal;
                }
                else
                {
                    continue;
                }

                // Project forward direction onto surface plane
                Vector3 forward = Vector3.forward;
                Vector3 surfaceForward = Vector3.ProjectOnPlane(forward, surfaceNormal).normalized;
                
                Vector3 thicknessDir = surfaceForward;
                
                if (drawVertical)
                    thicknessDir = Vector3.up;

                int vi = i * 2;

                verts[vi + 0] = transform.InverseTransformPoint(
                    surfacePoint - thicknessDir * thickness * 0.5f
                );
                verts[vi + 1] = transform.InverseTransformPoint(
                    surfacePoint + thicknessDir * thickness * 0.5f
                );

                uvs[vi + 0] = new Vector2(t, 0);
                uvs[vi + 1] = new Vector2(t, 1);

                if (i < segments)
                {
                    int ti = i * 6;

                    tris[ti + 0] = vi;
                    tris[ti + 1] = vi + 2;
                    tris[ti + 2] = vi + 1;

                    tris[ti + 3] = vi + 1;
                    tris[ti + 4] = vi + 2;
                    tris[ti + 5] = vi + 3;
                }
            }

            _mesh.Clear();
            _mesh.vertices = verts;
            _mesh.uv = uvs;
            _mesh.triangles = tris;
            _mesh.RecalculateNormals();
        }


        public void SaveData()
        {
            ES3.Save($"{transform.name}_lastZ", _lastZ);
        }

        public void LoadData()
        {
            _lastZ = ES3.Load($"{transform.name}_lastZ", -1000f);
        }
    }
}