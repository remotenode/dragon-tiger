using UnityEngine;
using DG.Tweening;
using System.Collections;
using System;

namespace Playmex.Cloth.Chips
{
    public class ChipstackLiftAnimation : MonoBehaviour, IChipstackLoseAnimation
    {
        public float height = 0.3f;
        public float duration = 0.5f;
        public float delay = 2f;

        public void Move(Transform chipStackTransform, Action callback = null)
        {
        }

        public IEnumerator Play(Transform chipStackTransform, Action callback = null)
        {
            if (chipStackTransform == null)
            {
                yield break;
            }

            yield return new WaitForSeconds(delay);
            var audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }

            for (var i = chipStackTransform.childCount - 1; i >= 0; i--)
            {
                var child = chipStackTransform.GetChild(i);
                child.DOLocalMoveY(height, duration / 2).SetEase(Ease.OutSine).OnComplete(() =>
                {
                    Destroy(child.gameObject);
                });

                yield return new WaitForSeconds(duration / chipStackTransform.childCount);
            }

            yield return new WaitForSeconds(duration);
            callback?.Invoke();
        }
    }
}