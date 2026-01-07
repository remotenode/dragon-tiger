using Playmex.Game.Data;

namespace Playmex.Game.Roads
{
    public abstract class SideRoad : BaccaratRoad
    {
        protected RoundResult _lastSreak = RoundResult.None;
        
        public void SetStreack(StreakType streakType)
        {
            if (streakType == StreakType.PingPong)
                AddResult(new GameResult(ResultFlag.Tiger));
            else if (streakType == StreakType.OneLoungeTwoBedrooms)
                AddResult(new GameResult(ResultFlag.Dragon));
            else if (streakType == StreakType.Connected || streakType == StreakType.Long)
                AddResult(new GameResult(ResultFlag.Tiger));
        }
        public override void AddResult(GameResult gameResult)
        {
            base.AddResult(gameResult);
            _lastSreak = gameResult.GetRoundResult();
        }
    }
}