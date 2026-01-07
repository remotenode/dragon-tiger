
using UnityEngine;
using DG.Tweening;

namespace JV.Utils
{
    public class AnimatedTranslation : MonoBehaviour, ITranslation
    {

        public float animationTime = 0.5f;
        public float delay = 0.0f;
        public Ease ease = Ease.OutBack;

        public void LocalTranslate(Vector3 position)
        {
            transform.DOKill();
            transform.DOLocalMove(position, animationTime).SetEase(ease).SetDelay(delay);
        }
        public void Translate(Vector3 position)
        {
            transform.DOKill();
            transform.DOMove(position, animationTime).SetEase(ease).SetDelay(delay);
        }
    }
}
