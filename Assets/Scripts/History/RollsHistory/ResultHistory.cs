using System;
using UnityEngine;
using Playmex.Game.Data;

namespace Playmex.History.Roll
{
    public class ResultHistory : MonoBehaviour
    {
        [SerializeField] private GameObject _columnPrefab;
        [SerializeField] private GameObject _tilePrefab;
        [SerializeField] private HistoryColors _historyColors;
        [SerializeField] private Transform _historyContent;
        [SerializeField] private Color _tileBlackColor;
        [SerializeField] private Color _tileWhiteColor;

        private ResultGrid _grid;

        private ResultColumn _currentColumn;

        private void Awake()
        {
            _grid = new ResultGrid(_historyContent.childCount);
        }
        public void DrawResult(GameResult result)
        {
        //     if (_grid.isHorizontalFull())
        //     {
        //         _grid.IncreaseWidth();
        //         RectTransform rect = Instantiate(_columnPrefab, _historyContent).GetComponent<RectTransform>();
        //         rect.pivot = new Vector2(0, 1);
        //     }

        //     Color color;
        //     bool sameResult = false;

        //     if (result.IsSmall)
        //     {
        //         sameResult = _lastResult == 1;
        //         _lastResult = 1;
        //         color = _historyColors.smallColor;
        //     }
        //     else if (result.IsBig)
        //     {
        //         sameResult = _lastResult == 2;
        //         _lastResult = 2;
        //         color = _historyColors.bigColor;
        //     }
        //     else
        //     {
        //         sameResult = _lastResult == 3;
        //         _lastResult = 3;
        //         color = _historyColors.defaultColor;
        //     }

        //     print(sameResult);

        //     if (sameResult && !_isFirst)
        //         _grid.AdvanceVertical();
        //     else
        //         _grid.AdvanceHorizontal();

        //     int[] coordenates = _grid.GetTilePosition();
        //     ResultColumn column = _historyContent.GetChild(coordenates[0]).GetComponent<ResultColumn>();
        //     Tile tile = column.AddTile(Instantiate(_tilePrefab, column.transform));

        //     tile.SetBackgroundColor((coordenates[0] + coordenates[1]) % 2 == 0 ? _tileBlackColor : _tileWhiteColor);
        //     tile.SetResultColor(color);


        //     _isFirst = false;
        }
    }
    public class ResultGrid
    {
        public int Width;
        public int Height;
        private int _x;
        private int _y;

        public int[] GetTilePosition() => new int[] { _x, _y };
        public int GetX() => _x;
        public int GetY() => _y;
        public bool isHorizontalFull() => _x >= Width;
        public ResultGrid(int width, int height = 1)
        {
            Width = width;
            Height = height;
            _x = 0;
            _y = 0;
        }
        public void Reset()
        {
            _y = 0;
            _x = 0;
        }
        public void IncreaseWidth(int value = 1)
        {
            Width += value > 0 ? value : 1;
        }
        public void AdvanceVertical()
        {
            _y++;
        }
        public void AdvanceHorizontal()
        {
            _x++;
            _y = 0;
        }
    }

}