using System.Collections.Generic;
using UnityEngine;

namespace Playmex.Cloth.Chips
{
    public class ChipSpawner : MonoBehaviour
    {
        [SerializeField] private List<Chip> chips;

        public void PopulateChipStack(ChipStack chipStack, float offset = 0)
        {
            chipStack.ClearStack();

            if (chipStack.value <= 0)
                return;

            int chipsCount = 0;
            int currentChipIndex = chips.Count - 1;
            float value = chipStack.value;

            while (value > 0)
            {
                value = Mathf.Round(value * 100f) / 100f;
                float nextValue = value - chips[currentChipIndex].value;

                if (nextValue < 0)
                {
                    currentChipIndex--;
                    if (currentChipIndex < 0)
                    {
                        value = 0;
                    }
                    continue;
                }

                value = nextValue;

                GameObject newChip = Instantiate(chips[currentChipIndex].prefab, chipStack.transform);
                newChip.transform.localPosition = new Vector3(
                    Constants.CHIP_X_OFFSET * (chipsCount),
                    Constants.CHIP_SPACING * (chipsCount + 1) + offset,
                    Constants.CHIP_Y_OFFSET * (chipsCount)
                );
                chipsCount++;
            }
        }
    }

    [System.Serializable]
    public class Chip
    {
        public GameObject prefab;
        public float value;
    }
}