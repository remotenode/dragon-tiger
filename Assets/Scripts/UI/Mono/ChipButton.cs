using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Playmex.UI
{
    public class ChipButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float _value;
        public float value => _value;
        private bool _isActive = true;
        public bool isActive { get => _isActive; set => _isActive = value; }
        public Sprite sprite => GetComponent<Image>().sprite;
        private ChipPanel _chipPanel;
        private TMP_Text _valueText;
        public GameObject circle;

        private void Start()
        {
            _chipPanel = GetComponentInParent<ChipPanel>();
            _valueText = GetComponentInChildren<TMP_Text>();
            _valueText.text = _value.ToString("0");

            if (_value == 1)
                _chipPanel.ShowSelected(this);
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            Select();
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_isActive)
                return;

            transform.DOScale(1.1f, .2f);
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOScale(1f, .2f);
        }
        public void Select()
        {
            if (!isActive)
                return;

            _chipPanel.ShowSelected(this);
            GetComponent<AudioSource>()?.Play();
            transform.DOShakeScale(.3f, .2f, 5, 0);
        }
    }
}