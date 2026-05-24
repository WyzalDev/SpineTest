using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts
{
    public class AnimationControlsUI : MonoBehaviour
    {
        [Header("Panel Settings")]
        [SerializeField] private RectTransform _hideShowPanelRect;
        [SerializeField] private Vector2 _hidedPanelPosition;

        [Header("Switch Button Settings")]
        [SerializeField] private Button _switchButton;
        [SerializeField] private Vector2 _hidedSwitchButtonPosition;

        private const string HideText = "|\n\\/";
        private const string ShowText = "/\\\n|";
        
        private Vector2 _showedPanelPosition;

        private Vector2 _showedSwitchButtonPosition;
        private RectTransform _switchButtonRect;
        private TMP_Text _switchButtonText;

        private bool _isShowed = false;

        private void Awake()
        {
            _switchButtonRect = _switchButton.GetComponent<RectTransform>();
            _switchButtonText = _switchButton.GetComponentInChildren<TMP_Text>();
        }

        private void Start()
        {
            _switchButton.onClick.AddListener(Switch);

            _showedPanelPosition = _hideShowPanelRect.anchoredPosition;
            _showedSwitchButtonPosition = _switchButtonRect.anchoredPosition;

            Show(0);
        }

        private void Switch()
        {
            DeactivateSwitchButton();

            if (_isShowed)
                Hide(1);
            else
                Show(1);
        }

        private void DeactivateSwitchButton()
        {
            _switchButton.interactable = false;
        }

        private void ActivateSwitchButton()
        {
            _switchButton.interactable = true;
        }

        private void Hide(float duration)
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_hideShowPanelRect.DOAnchorPos(_hidedPanelPosition, duration).SetEase(Ease.InOutCubic));
            sequence.Join(_switchButtonRect.DOAnchorPos(_hidedSwitchButtonPosition, duration).SetEase(Ease.InOutCubic));
            sequence.OnComplete(ActivateSwitchButton);

            _isShowed = false;
            _switchButtonText.text = HideText;
        }

        private void Show(float duration)
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_hideShowPanelRect.DOAnchorPos(_showedPanelPosition, duration).SetEase(Ease.InOutCubic));
            sequence.Join(_switchButtonRect.DOAnchorPos(_showedSwitchButtonPosition, duration).SetEase(Ease.InOutCubic));
            sequence.OnComplete(ActivateSwitchButton);

            _isShowed = true;
            _switchButtonText.text = ShowText;
        }

        private void OnDestroy()
        {
            _switchButton.onClick.RemoveListener(Switch);
        }
    }
}