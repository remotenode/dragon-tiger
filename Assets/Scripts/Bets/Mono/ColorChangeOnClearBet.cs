using UnityEngine;

namespace Playmex.Cloth.BetSpaces
{
    public class ColorChangeOnClearBet : MonoBehaviour, IClearBet
    {
        public Color clearColor = Color.white;
        public SpriteRenderer spriteRenderer;
        public Color color { get => clearColor; set => clearColor = value; }

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        public void ChangeColor()
        {
            spriteRenderer.color = clearColor;
        }
    }
}