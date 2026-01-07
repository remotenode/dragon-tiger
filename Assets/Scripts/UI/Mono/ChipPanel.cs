using UnityEngine;
using DG.Tweening;

namespace Playmex.UI
{
    public class ChipPanel : MonoBehaviour
    {
        private bool _isActive = true;
        protected ChipButton _selectedChip;
        protected ChipButton[] _chips;
        public CanvasGroup chipsCanvas;
        public RectTransform _rectTransform;
        public Vector2 showPosition;
        public Vector2 hidePosition = new Vector2(0, -200);

        public float selectedValue => _selectedChip.value;

        protected virtual void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _chips = GetComponentsInChildren<ChipButton>();
            chipsCanvas = GetComponent<CanvasGroup>();
            showPosition = _rectTransform.anchoredPosition;
        }

        public bool isActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                chipsCanvas.interactable = value;

                if (value){

                    chipsCanvas.DOFade(1, .3f);
                    _rectTransform.DOAnchorPos(showPosition, .5f).SetEase(Ease.OutSine);
                }
                else{
                    chipsCanvas.DOFade(0, .3f);
                    _rectTransform.DOAnchorPos(hidePosition, .5f).SetEase(Ease.OutSine);
                }
            }
        }
        public virtual void ShowSelected(ChipButton chip)
        {
            if (_selectedChip != null)
                _selectedChip.circle.SetActive(false);

            _selectedChip = chip;
            _selectedChip.circle.SetActive(true);
        }
    }
}
