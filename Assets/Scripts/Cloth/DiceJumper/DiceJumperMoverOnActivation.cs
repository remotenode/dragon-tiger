using UnityEngine;
using JV.Utils;

namespace Playmex.Cloth.Dice
{
    public class DiceJumperMoverOnActivation : MonoBehaviour, IObjectActivation
    {
        public Vector3 originalPosition;
        public Vector3 targetPosition;
        private ITranslation _translation;

        public void Awake()
        {
            _translation = GetComponent<ITranslation>();
            originalPosition = transform.localPosition;
        }
        public void SetActive(bool activate)
        {
            print("SetActive: " + activate);
            _translation.LocalTranslate(activate ? targetPosition : originalPosition);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(originalPosition, targetPosition);
            Gizmos.DrawSphere(originalPosition, .1f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(targetPosition, .1f);
        }
    }
}
