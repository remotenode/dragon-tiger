using System.Collections;
using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Roads
{
    public class DrawBigRoad : MonoBehaviour, IDrawResult
    {
        [SerializeField] private RoadBrush _brush;

        public IEnumerator DrawOn(RoadTile tile)
        {
            if (tile.IsEmpty())
                yield break;
                
            yield return tile.ClearTile();

            GameResult res = new GameResult(tile.storedResult);
            Transform tileTransform = tile.transform;
            
            if (res.Holds(ResultFlag.Dragon))
                _brush.Draw(BrushType.Circle, BrushColor.Blue).transform.SetParent(tileTransform, false);
            else if (res.Holds(ResultFlag.Tiger))
                _brush.Draw(BrushType.Circle, BrushColor.Red).transform.SetParent(tileTransform, false);

            if (res.Holds(ResultFlag.Tie))
                _brush.Draw(BrushType.Line, BrushColor.Green).transform.SetParent(tileTransform, false);
            if(res.Holds(ResultFlag.PerfectPair))
                _brush.Draw(BrushType.PlayerPair, BrushColor.Blue).transform.SetParent(tileTransform, false);
        }
    }
}
