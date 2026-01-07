using System;
using UnityEngine;
using UnityEngine.UI;

namespace Playmex.Game.Roads
{
    public enum BrushType { Circle, Dot, Line, PlayerPair, BankerPair, History }
    public enum BrushColor { Blue, Red, Green }
    public class RoadBrush : MonoBehaviour
    {
        [SerializeField] private GameObject _circlePrefab;
        [SerializeField] private GameObject _dotPrefab;
        [SerializeField] private GameObject _linePrefab;
        [SerializeField] private GameObject _pPairPrefab;
        [SerializeField] private GameObject _bPairPrefab;
        [SerializeField] private GameObject _historyPrefab;

        [Space(10)]
        [SerializeField] private Color _playerColor;
        [SerializeField] private Color _bankerColor;
        [SerializeField] private Color _tieColor;

        public GameObject Draw(BrushType type, BrushColor color)
        {
            GameObject prefab = GetPrefab(type);
            Color brushColor = GetColor(color);
            Image image = prefab.GetComponent<Image>();
            image.color = brushColor;

            return Instantiate(prefab);
        }

        private Color GetColor(BrushColor color)
        {
            return color switch
            {
                BrushColor.Blue => _playerColor,
                BrushColor.Red => _bankerColor,
                _ => _tieColor
            };
        }

        private GameObject GetPrefab(BrushType type)
        {
            return type switch
            {
                BrushType.Circle => _circlePrefab,
                BrushType.Dot => _dotPrefab,
                BrushType.Line => _linePrefab,
                BrushType.PlayerPair => _pPairPrefab,
                BrushType.BankerPair => _bPairPrefab,
                BrushType.History => _historyPrefab,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
    }
}
