using UnityEngine;

namespace Playmex.Cloth.BetSpaces
{
    public class ShowSpriteOnMouseHoverBetSpace : MonoBehaviour, IBetSpaceMouseHover
    {
        private BetSpace _betSpace;
        public SpriteRenderer spriteRenderer;
        [Space(10)]
        public Color hoverColor = Color.white;
        public Color idleColor = Color.white;

        public Color selectedColor { get => hoverColor; set => hoverColor = value; }
        public Color defaultColor { get => idleColor; set => idleColor = value; }

        private void Awake()
        {
            _betSpace = GetComponent<BetSpace>();
            if (spriteRenderer != null)
                spriteRenderer.color = idleColor;
        }
        public void OnMouseEnter()
        {
            if (spriteRenderer == null)
                return;

            spriteRenderer.color = hoverColor;
        }

        public void OnMouseExit()
        {
            if (spriteRenderer == null)
                return;

            spriteRenderer.color = idleColor;
        }
    }
}