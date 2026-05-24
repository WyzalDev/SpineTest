using DG.Tweening;
using UnityEngine;

namespace _Project.Scripts
{
    public class MoveUIToPosition : MonoBehaviour
    {
        [SerializeField] private Vector2 _endPosition;
        [SerializeField] private RectTransform _affectedPanel;

        [ContextMenu("Show")]
        public void MoveToEndPosition()
        {
            _affectedPanel.DOAnchorPos(_endPosition, 1).SetEase(Ease.InOutCubic);
        }
    }
}