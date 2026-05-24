using DG.Tweening;
using UnityEngine;

namespace _Project.Scripts
{
    [RequireComponent(typeof(Animator))]
    public class MovingCreature : MonoBehaviour
    {
        private static readonly int ActionTrigger = Animator.StringToHash("ActionTrigger");

        private Animator _animator;
        private float _endPointX;
        private float _moveTime;
        
        private Tweener _walkAnimation;

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        public void Initialize(float endPointX, float moveTime)
        {
            _endPointX = endPointX;

            if (moveTime <= 0f)
            {
                transform.position = new Vector2(_endPointX, transform.position.y);
                _animator.SetTrigger(ActionTrigger);
            }
            else
                _moveTime = moveTime;
        }

        private void Start()
        {
            if (_endPointX == 0 || _moveTime <= 0f)
                return;

            transform.DOMove(new Vector3(_endPointX, transform.position.y, transform.position.z), _moveTime)
                .OnComplete(() => _animator.SetTrigger(ActionTrigger)).SetLink(gameObject).SetEase(Ease.Linear);
        }
    }
}