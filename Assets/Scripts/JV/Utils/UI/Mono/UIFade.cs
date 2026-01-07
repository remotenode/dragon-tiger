using UnityEngine;
using DG.Tweening;

namespace JV.Utils.UI
{
    public class UIFade : MonoBehaviour, IUIFade
    {
        private CanvasGroup _rectTransform;
        public float animationTime = 0.5f;
        public float delay = 0.0f;
        public Ease ease = Ease.OutBack;
        public CanvasGroup canvasGroup { get => _rectTransform; set => _rectTransform = value; }

        public void Fade(float value)
        {
            canvasGroup.DOFade(value, animationTime).SetEase(ease).SetDelay(delay);
        }
    }
}
