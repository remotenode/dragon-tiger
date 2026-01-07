using Playmex.Game.Data;

namespace Playmex.Game.Roads
{
    public class BigRoad : BaccaratRoad
    {
        private int _pingPongCounter = 0;
        public bool onPingPong => _pingPongCounter > 3;

        public override void AddResult(GameResult gameResult)
        {
            base.AddResult(gameResult);

            if (!_streakContinue)
            {
                _pingPongCounter++;
            }
            else
            {
                _pingPongCounter = 0;
            }
        }
    }
}