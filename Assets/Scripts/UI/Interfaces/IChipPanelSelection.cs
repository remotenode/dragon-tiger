using UnityEngine;

namespace Playmex.UI
{
    public interface IChipPanelSelection
    {
        void Init();
        bool IsOnSelection(Vector3 selectionPosition);
        void DecreaseRadious();
        void IncreaseRadious();
    }
}
