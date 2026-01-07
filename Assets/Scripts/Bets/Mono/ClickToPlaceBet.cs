using UnityEngine;
using Playmex.Cloth.Chips;

namespace Playmex.Cloth.BetSpaces
{
    public class ClickToPlaceBet : MonoBehaviour, IPlaceChip
    {
        private ChipSpawner _chipSpawnerInstance;

        public void SetChipSpawner(ChipSpawner chipSpawner)
        {
            _chipSpawnerInstance = chipSpawner;
        }
        public void UpdateChipStack(ChipStack chipStack, float offset = 0)
        {
            _chipSpawnerInstance.PopulateChipStack(chipStack, offset);
        }
    }
}