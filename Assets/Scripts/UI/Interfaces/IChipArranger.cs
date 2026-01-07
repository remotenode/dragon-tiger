namespace Playmex.UI
{
    public interface IChipArranger
    {
        void AnimatedArrange(ChipButton[] chips);
        void Arrange(ChipButton[] chips);
    }

    public interface IChipIdleArrange : IChipArranger
    {

    }

    public interface IChipOnSelectedArrange : IChipArranger
    {

    }
}
