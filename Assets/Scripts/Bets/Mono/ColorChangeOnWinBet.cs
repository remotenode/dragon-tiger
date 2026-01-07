using UnityEngine;
using DG.Tweening;

namespace Playmex.Cloth.BetSpaces
{
    public class ColorChangeOnWinBet : MonoBehaviour, IWinBet
    {
        public Color winColor = Color.yellow;
        public SpriteRenderer spriteRenderer;
        public Color color { get => winColor; set => winColor = value; }
        public float time = 0.5f;

        [Range(1, 6)]
        public int flickeringCount = 4;

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        public void ChangeColor()
        {
            spriteRenderer.DOColor(winColor, .5f).SetEase(Ease.InOutFlash).SetLoops(flickeringCount * 2, LoopType.Yoyo);
        }
    }
}
