using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace _Project.Scripts
{
    public class ParticlesContainer : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _splashParticlePrefab;
        [SerializeField] private ParticleSystem _meleeHitParticlePrefab;
        [SerializeField] private ParticleSystem _biteParticlePrefab;

        private Dictionary<ParticleType, ObjectPool<ParticleSystem>> _particlesPools;

        private void Start()
        {
            _particlesPools = new Dictionary<ParticleType, ObjectPool<ParticleSystem>>();

            foreach (ParticleType value in Enum.GetValues(typeof(ParticleType)))
            {
                _particlesPools[value] = new ObjectPool<ParticleSystem>(() =>
                    {
                        var particle = Instantiate(value switch
                        {
                            ParticleType.Splash => _splashParticlePrefab,
                            ParticleType.MeleeHit => _meleeHitParticlePrefab,
                            ParticleType.Bite => _biteParticlePrefab,
                            _ => throw new ArgumentOutOfRangeException()
                        }, transform);

                        return particle;
                    },
                    x => x.gameObject.SetActive(true),
                    x => x.gameObject.SetActive(false),
                    x => Destroy(x.gameObject));
            }
        }

        public void PlayParticle(Vector2 position, ParticleType type)
        {
            var particle = _particlesPools[type].Get();

            particle.transform.position = position;
            particle.Play();

            StartCoroutine(ReleaseParticle(type, particle));
        }

        private IEnumerator ReleaseParticle(ParticleType type, ParticleSystem particle)
        {
            yield return new WaitUntil(() => !particle.IsAlive(true));
            _particlesPools[type].Release(particle);
        }

        public enum ParticleType
        {
            Splash,
            MeleeHit,
            Bite
        }
    }
}