using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts
{
    public class GameController : MonoBehaviour
    {
        [Header("Set UI Controls")]
        [SerializeField] private Button _startMZAnimationButton;
        [SerializeField] private Button _startSZAnimationButton;
        [SerializeField] private Toggle _skipWalkingAnimationToggle;

        [Header("Set Prefabs")]
        [SerializeField] private GameObject _muscularZombiePrefab;
        [SerializeField] private GameObject _spitterZombiePrefab;

        [Header("Set Points")] 
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _muscularZombiePathEndPoint;
        [SerializeField] private Transform _spitterZombiePathEndPoint;
        
        [Header("Set Move to point timings")]
        [SerializeField] private float _mzMoveToPointTime = 0.5f;
        [SerializeField] private float _szMoveToPointTime = 0.5f;

        [Header("Set Containers")]
        [SerializeField] private ProjectileContainer _projectileContainer;
        [SerializeField] private ParticlesContainer _particlesContainer;

        private bool _skipWalkingAnimation;
        private GameObject _zombie;

        private void Start()
        {
            _skipWalkingAnimationToggle.onValueChanged.AddListener(SetWalkingAnimation);
            _startMZAnimationButton.onClick.AddListener(SpawnMuscularZombie);
            _startSZAnimationButton.onClick.AddListener(SpawnSpitterZombie);
            
            _projectileContainer.Initialize(_particlesContainer);
        }

        private void SpawnSpitterZombie()
        {
            SpawnZombie(_spitterZombiePathEndPoint, _szMoveToPointTime, _spitterZombiePrefab);

            if (_zombie.TryGetComponent<SpitterZombieLogic>(out var szComponent))
                szComponent.Initialize(_projectileContainer);
        }

        private void SpawnMuscularZombie()
        {
            SpawnZombie(_muscularZombiePathEndPoint, _mzMoveToPointTime, _muscularZombiePrefab);

            if (_zombie.TryGetComponent<MuscularZombieLogic>(out var mzComponent))
                mzComponent.Initialize(_particlesContainer);
        }

        private void SpawnZombie(Transform endPoint, float moveToPointTime, GameObject zombiePrefab)
        {
            if (_zombie != null)
                Destroy(_zombie);

            _zombie = Instantiate(zombiePrefab, _spawnPoint.position, Quaternion.identity);

            if (!_zombie.TryGetComponent<MovingCreature>(out var movingCreature))
                return;

            movingCreature.Initialize(endPoint.position.x, _skipWalkingAnimation ? 0f : moveToPointTime);
        }

        private void SetWalkingAnimation(bool value)
        {
            _skipWalkingAnimation = value;
        }

        private void OnDestroy()
        {
            _skipWalkingAnimationToggle.onValueChanged.RemoveListener(SetWalkingAnimation);
            _startMZAnimationButton.onClick.RemoveListener(SpawnMuscularZombie);
            _startSZAnimationButton.onClick.RemoveListener(SpawnSpitterZombie);
        }
    }
}