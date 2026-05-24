using UnityEngine;

namespace _Project.Scripts
{
    public class SpitterZombieLogic : MovingCreature
    {
        [Header("Shoot Settings")]
        [SerializeField] private float _shootForce;
        [SerializeField] private float _shootAngle;
        [SerializeField] private Transform _shootPoint;
        
        private ProjectileContainer _container;

        public void Initialize(ProjectileContainer container)
        {
            _container = container;
        }

        public void OnSpit()
        {
            //Compatibility with editor changing in runtime 
            var rad = _shootAngle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            var projectile = _container.GetProjectile();

            projectile.transform.position = _shootPoint.position;
            projectile.transform.rotation = Quaternion.identity;
            projectile.GetComponent<Rigidbody2D>().AddForce(direction * _shootForce, ForceMode2D.Impulse);
            projectile.RotateToVelocity();
        }
    }
}