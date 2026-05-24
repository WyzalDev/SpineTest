using UnityEngine;

namespace _Project.Scripts
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rb;

        private ProjectileContainer _container;

        public void Initialize(ProjectileContainer container)
        {
            _container = container;
        }

        //Rotation by proj velocity
        private void FixedUpdate()
        {
            RotateToVelocity();
        }

        public void RotateToVelocity()
        {
            var angle = Mathf.Atan2(_rb.linearVelocity.y, _rb.linearVelocity.x) * Mathf.Rad2Deg - 180f;
            _rb.MoveRotation(Quaternion.Euler(0f, 0f, angle));
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.collider.CompareTag("Player"))
                _container.OnProjectileHit(this);
        }

        public void Restore()
        {
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
        }
    }
}