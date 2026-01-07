using UnityEngine;
using UnityEngine.UI;

namespace Playmex.UI.Menu
{
    public class ClothSettings : MenuToggleGroup
    {
        [SerializeField] private Material _clothMat;
        public override void Select(MenuToggle selected)
        {
            base.Select(selected);
            
            Color color = selected.GetComponent<Image>().color;
            _clothMat.color = color;
        }
    }
}