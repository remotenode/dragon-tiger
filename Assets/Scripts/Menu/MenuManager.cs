using UnityEngine;
using Playmex.Cloth;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Playmex.UI.Menu
{
    public class MenuManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public bool IsActive { get; private set; } = false;
        public Color NormalColor = Color.white;
        public Color HoverColor = Color.white;
        public Color PressedColor = Color.white;
        private MenuButton _currentButton;
        private bool _isHovering = false;
        private CanvasGroup _canvasGroup;
        public GameObject background;
        [SerializeField] private ClothManager _clothHandler;
        [SerializeField] private UIHandler _uiHandler;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && IsActive)
            {
                if (!_isHovering)
                {
                    Disable();
                }
            }
        }
        private void OnEnable()
        {
            EnableBets(false);
            IsActive = true;
            background.SetActive(true);
            Sequence sequence = DOTween.Sequence();
            sequence
                .Append(transform.DOLocalMoveY(0, 0))
                .Join(_canvasGroup.DOFade(0, 0))
                .Append(transform.DOLocalMoveY(-20, .3f).SetEase(Ease.OutSine))
                .Join(_canvasGroup.DOFade(1, .3f));
        }

        public void Disable()
        {
            if (_currentButton != null)
            {
                _currentButton.ShowWindow(false);
                _currentButton.image.color = NormalColor;
                _currentButton = null;
            }

            IsActive = false;
            Sequence sequence = DOTween.Sequence();
            sequence
                .Append(transform.DOLocalMoveY(-20, 0))
                .Join(_canvasGroup.DOFade(1, 0))
                .Append(transform.DOLocalMoveY(0, .2f).SetEase(Ease.OutSine))
                .Join(_canvasGroup.DOFade(0, .2f))
                .OnComplete(() =>
                {
                    background.SetActive(false);
                    gameObject.SetActive(false);
                    
                    EnableBets(!GameLoop.GameManager.isGameStarted);
                });
        }
        public void SelectButton(MenuButton button)
        {
            if (button == null)
                return;

            if (_currentButton != null)
            {
                _currentButton.ShowWindow(false);
                _currentButton.image.color = NormalColor;
            }

            _currentButton = button;
            _currentButton.image.color = PressedColor;
            _currentButton.ShowWindow(true);
        }
        private void EnableBets(bool enable)
        {
            _clothHandler.betsEnabled = enable;
            _uiHandler.ShowChips(enable);
            _uiHandler.EnableButtons(enable);
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovering = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovering = false;
        }
    }
}