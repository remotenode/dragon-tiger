using UnityEngine;
using System.Collections.Generic;

namespace Playmex.UI.Menu
{
    public abstract class MenuToggleGroup : MonoBehaviour
    {
        private MenuToggle[] _menuToggles;
        private MenuToggle _selected;

        protected void Awake()
        {
            _menuToggles = GetComponentsInChildren<MenuToggle>();
        }

        public virtual void Select(MenuToggle selected)
        {
            if (_selected != null)
            {
                _selected.ShowCheckmark(false);
                _selected.isOn = false;
            }

            _selected = selected;
            _selected.isOn = true;
            _selected.ShowCheckmark(true);
        }

    }
}