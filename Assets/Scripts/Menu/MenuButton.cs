using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Playmex.UI.Menu
{
    public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        public GameObject window;
        public UnityEvent OnClick;
        public Image image;
        private MenuManager _menuManager;

        private void Start()
        {
            image = GetComponent<Image>();
            _menuManager = GetComponentInParent<MenuManager>();
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_menuManager.IsActive)
                return;

            OnClick?.Invoke();

            ShowWindow(true);
            _menuManager.SelectButton(this);
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_menuManager.IsActive)
                return;
            image.color = _menuManager.HoverColor;
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_menuManager.IsActive)
                return;
            image.color = _menuManager.NormalColor;
        }
        public void ShowWindow(bool show)
        {
            if (!_menuManager.IsActive)
                return;
            if (window != null)
            {
                window.SetActive(show);
            }
        }
    }
}