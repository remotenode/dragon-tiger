using UnityEngine;

namespace Playmex.UI
{
    public class ChipPanelRadiousSelection : MonoBehaviour, IChipPanelSelection
    {
        public float minimalActiveRadious = 50f;
        public float maximalActiveRadious = 130f;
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
            return distance < _activeRadious;
        }

    }
}