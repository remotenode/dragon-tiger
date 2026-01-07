using UnityEngine;
using DG.Tweening;

namespace Playmex.UI
{
    public class CircleChipArrange : MonoBehaviour, IChipOnSelectedArrange
    {
        public float radious = 70f;
        public float angle = 180f;
        public float animationTime = 1f;
        public Ease ease = Ease.OutSine;
        public void AnimatedArrange(ChipButton[] chips)
        {
            Vector3 pivot = new Vector3(-radious, 0, 0);
            int count = (chips.Length - 1) == 0 ? 1 : (chips.Length - 1);
            foreach (ChipButton chip in chips)
            {
                chip.transform.DOKill();
                chip.transform.DOLocalMove(pivot, animationTime, true).SetEase(ease);
                chip.transform.localRotation = Quaternion.Euler(0, 0, -90);
                chip.isActive = true;
                pivot = Quaternion.AngleAxis(-angle / count, transform.forward) * pivot;
            }
        }

        public void Arrange(ChipButton[] chips)
        {
            Vector3 pivot = new Vector3(-radious, 0, 0);
            int count = (chips.Length - 1) == 0 ? 1 : (chips.Length - 1);
            foreach (ChipButton chip in chips)
            {
                chip.transform.localPosition = pivot;
                chip.transform.localRotation = Quaternion.Euler(0, 0, -90);
                chip.isActive = true;
                pivot = Quaternion.AngleAxis(-angle / count, transform.forward) * pivot;
            }
        }
    }
}