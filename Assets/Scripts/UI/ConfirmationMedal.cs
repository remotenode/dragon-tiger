using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class ConfirmationMedal : MonoBehaviour
    {
        public Vector3 startLocalPosition;
        public Vector3 endLocalPosition;
        public float fromScale = 2.5f;
        public Ease ease;
        public float animationTime = 1f;

        private void OnEnable()
        {
            transform.position = startLocalPosition;
            transform.localScale = fromScale * Vector3.one;
            transform.DOLocalMove(endLocalPosition, animationTime).SetEase(ease);
            transform.DOScale(1, animationTime).SetEase(ease);
        }

        private void OnDrawGizmosSelected()
        {
            var parent = transform.parent;
            var start = parent.TransformPoint(startLocalPosition);
            var end = parent.TransformPoint(endLocalPosition);
            Gizmos.color = Color.white;
            Gizmos.DrawLine(start, end);
        }
    }
}