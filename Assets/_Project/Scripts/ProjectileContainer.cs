using UnityEngine;
using UnityEngine.Pool;

namespace _Project.Scripts
{
    public class ProjectileContainer : MonoBehaviour
    {
        [SerializeField] private Projectile _spitProjectilePrefab;
        [SerializeField] private Vector3 _particleOffset;

        private ParticlesContainer _particlesContainer;
        private ObjectPool<Projectile> _projectilePool;

        public void Initialize(ParticlesContainer particlesContainer)
        {
            _particlesContainer = particlesContainer;
        }

        private void Start()
        {
            _projectilePool = new ObjectPool<Projectile>(
                () =>
                {
                    var projectile = Instantiate(_spitProjectilePrefab, transform);
                    projectile.Initialize(this);

                    return projectile;
                },
                x => x.gameObject.SetActive(true),
                x =>
                {
                    x.Restore();
                    x.gameObject.SetActive(false);
                });
        }

        public void OnProjectileHit(Projectile projectile)
        {
            _particlesContainer.PlayParticle(projectile.transform.position + _particleOffset, ParticlesContainer.ParticleType.Splash);
            _projectilePool.Release(projectile);
        }

        public Projectile GetProjectile()
        {
            return _projectilePool.Get();
        }
    }
}