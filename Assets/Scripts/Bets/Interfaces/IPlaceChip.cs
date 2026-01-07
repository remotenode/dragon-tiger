namespace Playmex.Cloth.Chips
{
    public interface IPlaceChip
    {
        void SetChipSpawner(ChipSpawner chipSpawner);
        void UpdateChipStack(ChipStack chipStack, float offset = 0);
    }
}