using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public abstract class BaccaratRoad : MonoBehaviour
    {
        protected RoadGrid _grid;
        [SerializeField] protected Transform _gridContent;
        [SerializeField] protected int _width;
        [SerializeField] protected int _height;
        protected bool _streakContinue = false;
        public bool streakContinues => _streakContinue;
        public int width => _width;
        public int height => _height;

        protected IDrawResult _drawResult;

        protected void Start()
        {
            _grid = new RoadGrid(_width, _height);
            _drawResult = GetComponent<IDrawResult>();
        }
        public virtual void AddResult(GameResult gameResult)
        {
            if (gameResult.IsNull())
                return;

            RoadTile tile = BindTileToResult(gameResult);
            StartCoroutine(_drawResult.DrawOn(tile));
        }
        public Transform GetOffsetColumn(int offset)
        {
            if(_grid.x + offset < 0 || _grid.x + offset >= _width)
                return null;

            return _gridContent.GetChild(_grid.x + offset);
        }
        public Transform GetCurrentColumn() => _gridContent?.GetChild(_grid.x);
        public RoadTile GetCurrentTile() => _gridContent?.GetChild(_grid.x).GetChild(_grid.y).GetComponent<RoadTile>();

        protected virtual RoadTile BindTileToResult(GameResult gameResult)
        {
            RoadTile currentTile = GetCurrentTile();

            if (gameResult.Holds(ResultFlag.Tie))
            {
                currentTile.UpdateResult(gameResult);
                return currentTile;
            }

            _streakContinue = gameResult.IsEqualResult(currentTile.storedResult);

            if (_streakContinue)
            {
                if (!_grid.Translate(0, 1))
                {
                    if (!_grid.Translate(1, 0))
                        OffsetColumn();
                }
                currentTile = GetCurrentTile();

                if (currentTile.IsMarked())
                {
                    if (!_grid.Translate(1, 0))
                        OffsetColumn();

                    currentTile = GetCurrentTile();
                }
            }
            else if (!currentTile.IsEmpty())
            {
                _grid.ResetY();
                if (!_grid.Translate(1, 0))
                    OffsetColumn();

                currentTile = GetCurrentTile();
            }

            currentTile.UpdateResult(gameResult);
            return currentTile;
        }
        protected void OffsetColumn()
        {
            Transform column = _gridContent.GetChild(0);
            column.SetAsLastSibling();

            for (int i = 0; i < column.childCount; i++)
            {
                column.GetChild(i).GetComponent<RoadTile>().ResetTile();
            }
        }
    }
}