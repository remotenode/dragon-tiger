using Playmex.Game.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class Road : MonoBehaviour
    {
        [SerializeField] private int _width;
        [SerializeField] private int _height;
        [SerializeField] private int _showColumnOffset = 1;
        [SerializeField, Space(5)] protected Transform _content;

        private List<RoadColumn> _columns;
        private RoadColumn _dragonColumn;
        private int _selectedColumnIndex = 0;

        private int _nextColumnIndex => _selectedColumnIndex + 1;
        private RoadColumn _selectedColumn => _columns[_selectedColumnIndex];
        private RoadColumn _nextColumn => _columns[_nextColumnIndex];

        public int Width => _width;
        public int Height => _height;

        private IDrawResult _drawResult;
        public bool isSameResult = false;

        private void Start()
        {
            RoadColumn[] columns = _content.GetComponentsInChildren<RoadColumn>();
            _columns = new List<RoadColumn>(columns);
            _drawResult = GetComponent<IDrawResult>();
        }

        public virtual void AddResult(GameResult gameResult)
        {
            if (gameResult.IsNull())
                return;

            RoadTile tile = _selectedColumn.SetResult(gameResult);
            if (tile == null)
                return;

            StartCoroutine(_drawResult.DrawOn(tile));
        }

        public virtual RoadColumn SelectNextAviableColumn()
        {
            if (_nextColumnIndex == _columns.Count - _showColumnOffset)
                OffsetFirstColumn();

            _selectedColumnIndex++;
            return _selectedColumn;
        }
        public void SelectNextDragonColumn(int dragonTailIndex)
        {
            if (_nextColumnIndex == _columns.Count)
                OffsetFirstColumn();

            _selectedColumn.SetDragonTailIndex(dragonTailIndex);
        }
        protected void OffsetFirstColumn()
        {
            _columns[0].transform.SetAsLastSibling();

            RoadColumn tmp = _columns[0];
            tmp.Clear();
            _columns.RemoveAt(0);
            _columns.Add(tmp);

            _selectedColumnIndex--;
        }

        public int CheckTilesByOffset(int offset)
        {
            int colIndex = _selectedColumnIndex - offset;
            int tileIndex = _selectedColumn.selectedTileIndex;

            if (colIndex < 0 || tileIndex - 1 < 0)
                return -1;

            bool check = IsTileEmpty(colIndex, tileIndex - 1);
            check &= IsTileEmpty(colIndex, tileIndex);

            if (check)
                return 1;
            else
                return 0;
        }
        public int CompareColumnsDepht(int offset)
        {
            int colIndex = _selectedColumnIndex - offset;

            if (colIndex < 0)
                return -1;

            bool check = HasShameDepth(colIndex);
            if (check)
                return 1;
            else
                return 0;
        }

        public int GetColumnDepth(int colIndex)
        {
            if (colIndex < 0)
                return -1;

            return _columns[colIndex].GetDepth();
        }

        public bool HasShameDepth(int otherColIndex){
            int depth = GetColumnDepth(otherColIndex);
            int currentDepth = GetColumnDepth(_selectedColumnIndex);

            return (depth == currentDepth);
        }

        public bool IsTileEmpty(int col, int row)
        {
            RoadColumn column = _columns[col];
            return column.IsTileEmpty(row);
        }
    }
}
