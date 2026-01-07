using UnityEngine;
using DG.Tweening;

namespace JV.Utils.UI
{
    public class UI2DTranslation : MonoBehaviour, IUITranslation
    {
        private RectTransform _rectTransform;
        public float animationTime = 0.5f;
        public float delay = 0.0f;
        public Ease ease = Ease.OutBack;
        public RectTransform rectTransform { get => _rectTransform; set => _rectTransform = value; }

        public void Translate(Vector2 position)
        {
            _rectTransform.DOKill();
            _rectTransform.DOAnchorPos(position, animationTime).SetEase(ease).SetDelay(delay);
        }
    }
}
