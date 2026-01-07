using Playmex.Game.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class HistoryColumn : RoadColumn
    {
        public override RoadTile SetResult(GameResult gameResult)
        {
            RoadTile lastTile = selectedTile;

            lastTile.UpdateResult(gameResult);
            _selectedTileIndex++;

            if (_selectedTileIndex >= _tiles.Count)
                _road.SelectNextAviableColumn();
            
            return lastTile;
        }
    }
}
