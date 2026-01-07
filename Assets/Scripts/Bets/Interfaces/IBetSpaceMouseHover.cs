using UnityEngine;

namespace Playmex.Cloth.BetSpaces
{
    public interface IBetSpaceMouseHover
    {
        Color selectedColor { get; set; }
        Color defaultColor { get; set; }

        void OnMouseEnter();
        void OnMouseExit();
    }
}
