namespace Playmex.Cards.Deal
{
    public interface IScoreView
    {
        void UpdateScoreView(string score);
        void ResetScoreView();
        void SetOutcome(string outcome);
        void Win();
    }
}