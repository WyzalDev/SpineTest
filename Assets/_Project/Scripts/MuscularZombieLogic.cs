using UnityEngine;

namespace _Project.Scripts
{
    public class MuscularZombieLogic : MovingCreature
    {
        [Header("Set spawn points")]
        [SerializeField] private Transform _firstParticleSpawnPoint;
        [SerializeField] private Transform _secondParticleSpawnPoint;

        private ParticlesContainer _particlesContainer;

        public void Initialize(ParticlesContainer particlesContainer)
        {
            _particlesContainer = particlesContainer;
        }

        public void OnAttack()
        {
            _particlesContainer.PlayParticle(_firstParticleSpawnPoint.position,
                ParticlesContainer.ParticleType.MeleeHit);
        }

        public void OnBite()
        {
            _particlesContainer.PlayParticle(_secondParticleSpawnPoint.position,
                ParticlesContainer.ParticleType.Bite);
        }
    }
}