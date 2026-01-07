using UnityEngine;
using DG.Tweening;
using System.Collections;
using System;

namespace Playmex.Cloth.Chips
{
    public class ChipstackCascadeAnimation : MonoBehaviour, IChipstackWinAnimation
    {
        public float fromHeight = 1f;
        public float duration = 0.5f;
        public float delay = 2f;

        public void Move(Transform chipStackTransform, Action callback = null)
        {
            chipStackTransform.DOMove(Camera.main.transform.position + new Vector3(0, 0, -5), duration)
                .SetDelay(delay)
                .SetEase(Ease.InSine)
                .OnStart(() => { GetComponent<AudioSource>()?.Play(); })
                .OnComplete(() => { callback?.Invoke(); });
        }

        public IEnumerator Play(Transform chipStackTransform, Action callback = null)
        {
            yield return null;
            if (chipStackTransform == null)
            {
                yield break;
            }

            var audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }

            var timePerChip = duration / chipStackTransform.childCount;
            for (var j = 0; j < chipStackTransform.childCount; j++)
            {
                var child = chipStackTransform.GetChild(j);
                child.DOLocalMove(new Vector3(0, j * Constants.CHIP_SPACING, j * Constants.CHIP_Y_OFFSET), timePerChip)
                    .SetDelay(timePerChip)
                    .SetEase(Ease.OutBounce);
                yield return new WaitForSeconds(timePerChip);
            }

            yield return new WaitForSeconds(duration);

            callback?.Invoke();
        }
    }
}