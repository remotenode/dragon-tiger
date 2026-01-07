using UnityEngine;
using DG.Tweening;

namespace Playmex.UI
{
    public class StackChipArrange : MonoBehaviour, IChipIdleArrange
    {
        public float lenght = 10f;
        public float animationTime = 1f;
        public Ease ease = Ease.OutSine;
        public void AnimatedArrange(ChipButton[] chips)
        {
            int count = 0;
            for (int i = chips.Length - 1; i >= 0; i--)
            {
                float displacement = count++ * lenght;
                ChipButton chip = chips[i];
                chip.isActive = false;
                
                chip.transform.DOKill();
                chip.transform.DOLocalMove(new Vector3(0, -displacement, 0), animationTime, true).SetEase(ease);
                chip.transform.localRotation = Quaternion.identity;
            }
        }

        public void Arrange(ChipButton[] chips)
        {
            int count = 0;
            for (int i = chips.Length - 1; i >= 0; i--)
            {
                float displacement = count++ * lenght;
                ChipButton chip = chips[i];
                chip.isActive = false;
                chip.transform.localPosition = new Vector3(0, -displacement, 0);
                chip.transform.localRotation = Quaternion.identity;
            }
        }
    }
}