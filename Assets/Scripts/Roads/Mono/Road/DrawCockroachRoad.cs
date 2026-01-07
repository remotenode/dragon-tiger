using System.Collections;
using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class DrawCockroachRoad : MonoBehaviour, IDrawResult
    {
        [SerializeField] private RoadBrush _brush;

        public IEnumerator DrawOn(RoadTile tile)
        {
            if (tile.IsEmpty())
                yield break;

            GameResult res = new GameResult(tile.storedResult);

            if (!res.Holds(ResultFlag.Tie))
                yield return tile.ClearTile();

            Transform tileTransform = tile.transform;

            switch (res.GetRoundResult())
            {
                case RoundResult.Blue:
                    _brush.Draw(BrushType.Line, BrushColor.Blue).transform.SetParent(tileTransform, false);
                    break;
                case RoundResult.Red:
                    _brush.Draw(BrushType.Line, BrushColor.Red).transform.SetParent(tileTransform, false);
                    break;
            }
        }
    }
}