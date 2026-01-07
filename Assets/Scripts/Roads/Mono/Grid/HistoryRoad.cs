using Playmex.Game.Data;

namespace Playmex.Game.Roads
{
    public class HistoryRoad : BaccaratRoad
    {
        protected override RoadTile BindTileToResult(GameResult gameResult)
        {
            RoadTile currentTile = GetCurrentTile();
            currentTile.UpdateResult(gameResult);

            if (!_grid.Translate(0, 1))
            {
                _grid.ResetY();
                if (!_grid.Translate(1, 0))
                    OffsetColumn();
            }
            return currentTile;
        }
    }
}