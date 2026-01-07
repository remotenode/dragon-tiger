using Playmex.Game.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class RoadColumn : MonoBehaviour
    {
        [SerializeField] protected Road _road;

        protected List<RoadTile> _tiles;
        protected int _selectedTileIndex = 0;
        protected int _nextTileIndex => _selectedTileIndex + 1;

        public RoadTile selectedTile => _tiles[_selectedTileIndex];
        public RoadTile nextTile => _tiles[_nextTileIndex];
        public bool IsFirstTileEmplty() => _tiles[0].IsEmpty();
        internal bool IsTileEmpty(int row) => _tiles[row].IsEmpty();
        

        public int selectedTileIndex=> _selectedTileIndex;
        private void Awake() => PopulateTiles();

        internal void SetDragonTailIndex(int dragonTailIndex) => _selectedTileIndex = dragonTailIndex;

        public virtual RoadTile SetResult(GameResult gameResult)
        {
            RoadTile currentTile = selectedTile;

            if (gameResult.Holds(ResultFlag.Tie))
            {
                if (currentTile.Contains(ResultFlag.Tie))
                    return currentTile;

                currentTile.UpdateResult(gameResult);
                return currentTile;
            }

            bool isSameResult = gameResult.IsEqualResult(currentTile.storedResult);
            _road.isSameResult = isSameResult;

            if (isSameResult)
            {
                if (_selectedTileIndex >= _tiles.Count)
                {
                    _road.SelectNextDragonColumn(_selectedTileIndex);
                    return null;
                }
                else
                {
                    _selectedTileIndex++;
                    currentTile = selectedTile;
                }

                currentTile.UpdateResult(gameResult);
                return currentTile;
            }
            else
            {
                if (currentTile.IsMarked())
                {
                    RoadColumn roadCol = _road.SelectNextAviableColumn();
                    return roadCol.SetResult(gameResult);
                }
                else
                {
                    currentTile.UpdateResult(gameResult);
                    return currentTile;
                }
            }
        }
        private void PopulateTiles()
        {
            RoadTile[] tiles = GetComponentsInChildren<RoadTile>();
            _tiles = new List<RoadTile>(tiles);
        }
        public void Clear()
        {
            PopulateTiles();

            foreach (RoadTile tile in _tiles)
            {
                tile.ResetResult();
                StartCoroutine(tile.ClearTile());
            }
        }
        public int GetDepth()
        {
            int depth = 0;

            foreach (RoadTile tile in _tiles)
            {
                if(!tile.IsEmpty())
                    depth++;                
            }
            return depth;
        }
    }
}