using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.Gameplay.Particles
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance;

        [SerializeField] private List<VFXConfig> configs;
        
        private class Pool
        {
            public Queue<ParticleSystem> Queue = new();
            public Transform Parent;
        }

        private readonly Dictionary<VFXConfig, Pool> _pools = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            Initialize();
        }

        private void Initialize()
        {
            foreach (var config in configs)
            {
                if (config == null) continue;

                var pool = new Pool();

                var parentGO = new GameObject($"VFXPool_{config.name}");
                parentGO.transform.SetParent(transform);
                pool.Parent = parentGO.transform;

                for (int i = 0; i < config.poolSize; i++)
                {
                    var ps = Instantiate(config.particlePrefab, pool.Parent);
                    ps.gameObject.SetActive(false);

                    pool.Queue.Enqueue(ps);
                }

                _pools.Add(config, pool);
            }
        }

        // -------------------------
        // PUBLIC API
        // -------------------------

        public void Play(VFXConfig config, VFXPlaySettings settings)
        {
            if (config == null)
            {
                Debug.LogError("VFXConfig is null");
                return;
            }

            if (!_pools.TryGetValue(config, out var pool))
            {
                Debug.LogError($"No pool for config: {config.name}");
                return;
            }

            var ps = Get(pool, config);

            ApplyTransform(ps, settings);
            ApplyParticleOverrides(ps, settings);

            ps.gameObject.SetActive(true);
            ps.Play();

            StartCoroutine(ReturnToPool(config, ps));
        }

        // -------------------------
        // INTERNALS
        // -------------------------

        private ParticleSystem Get(Pool pool, VFXConfig config)
        {
            if (pool.Queue.Count > 0)
                return pool.Queue.Dequeue();

            // fallback
            var ps = Instantiate(config.particlePrefab, pool.Parent);
            ps.gameObject.SetActive(false);

            return ps;
        }

        private void ApplyTransform(ParticleSystem ps, VFXPlaySettings settings)
        {
            Transform psTrans = ps.transform;
            psTrans.SetPositionAndRotation(settings.position, settings.rotation);
        }
        
        private void ApplyParticleOverrides(ParticleSystem ps, VFXPlaySettings settings)
        {
            var shape = ps.shape;
            shape.scale = settings.shapeScale;
        }

        private IEnumerator ReturnToPool(VFXConfig config, ParticleSystem ps)
        {
            var main = ps.main;

            float lifetime = GetLifetime(main);
            float duration = main.duration + lifetime;

            yield return new WaitForSeconds(duration);

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);

            _pools[config].Queue.Enqueue(ps);
        }

        private float GetLifetime(ParticleSystem.MainModule main)
        {
            return main.startLifetime.mode switch
            {
                ParticleSystemCurveMode.TwoConstants => main.startLifetime.constantMax,
                ParticleSystemCurveMode.Constant => main.startLifetime.constant,
                _ => main.startLifetime.constantMax
            };
        }
    }
}