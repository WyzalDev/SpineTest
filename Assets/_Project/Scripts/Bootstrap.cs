using UnityEngine;

namespace _Project.Scripts
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private MoveUIToPosition _moveUIToPosition;
        [SerializeField] private GameController _gameController;
        [SerializeField] private Animator _carAnimator;

        private static readonly int StartIdle = Animator.StringToHash("StartIdle");

        public void EntranceEvent()
        {
            _gameController.gameObject.SetActive(true);
            _moveUIToPosition.MoveToEndPosition();
            _carAnimator.SetTrigger(StartIdle);
        }
    }
}