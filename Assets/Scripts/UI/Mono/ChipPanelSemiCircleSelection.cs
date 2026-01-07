using UnityEngine;

namespace Playmex.UI
{
    public class ChipPanelSemiCircleSelection : MonoBehaviour, IChipPanelSelection
    {
        public float minimalActiveRadious = 50f;
        public float maximalActiveRadious = 130f;
        public float verticalThreshold = -20;
        private float _activeRadious;

        public void DecreaseRadious()
        {
            _activeRadious = minimalActiveRadious;
        }
        public void IncreaseRadious()
        {
            _activeRadious = maximalActiveRadious;
        }
        public void Init()
        {
            _activeRadious = minimalActiveRadious;
        }
        public bool IsOnSelection(Vector3 selectionPosition)
        {            
            float distance = Vector3.Distance(selectionPosition, transform.position);
            bool isOnThreshold = selectionPosition.y - transform.position.y >= verticalThreshold;
            return distance < _activeRadious && isOnThreshold;
        }
    }
}