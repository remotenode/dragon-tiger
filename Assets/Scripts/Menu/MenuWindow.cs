using UnityEngine;
using DG.Tweening;


namespace Playmex.UI.Menu
{
    public class MenuWindow : MonoBehaviour
    {
        private CanvasGroup _canvasGroup;
        public float yOffset = 30;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }
        private void OnEnable()
        {
            Sequence sequence = DOTween.Sequence();
            sequence
                .Append(transform.DOLocalMoveY(yOffset, 0))
                .Join(_canvasGroup.DOFade(0, 0))
                .Append(transform.DOLocalMoveY(0, .3f).SetEase(Ease.OutSine))
                .Join(_canvasGroup.DOFade(1, .3f));
        }
    }
}