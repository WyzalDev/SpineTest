using System;
using UnityEngine;

namespace _Project.Scripts
{
    [RequireComponent(typeof(Animator))]
    public class TreeAnimation : MonoBehaviour
    {
        [SerializeField] private AnimationType _type;

        private static readonly int IsRight = Animator.StringToHash("IsRight");

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            _animator.SetBool(IsRight, _type switch
            {
                AnimationType.Left => false,
                AnimationType.Right => true
            });
        }
    }

    public enum AnimationType
    {
        Left,
        Right
    }
}