using UnityEngine;
using UnityEngine.EventSystems;

namespace Playmex.UI.Menu
{
    public class MenuToggle : MonoBehaviour, IPointerDownHandler
    {
        public bool isOn = false;
        private MenuToggleGroup _menuToggleGroup;
        [SerializeField] GameObject _checkmark;

        private void Awake()
        {
            _menuToggleGroup = GetComponentInParent<MenuToggleGroup>();
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            _menuToggleGroup.Select(this);
        }
        public void ShowCheckmark(bool show)
        {
            _checkmark.SetActive(show);
        }
    }
}