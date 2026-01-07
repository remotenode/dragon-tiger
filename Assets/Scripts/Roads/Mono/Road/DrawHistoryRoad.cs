using System.Collections;
using Playmex.Game.Data;
using UnityEngine;
using TMPro;

namespace Playmex.Game.Roads
{
    public class DrawHistoryRoad : MonoBehaviour, IDrawResult
    {
        [SerializeField] private RoadBrush _brush;

        public IEnumerator DrawOn(RoadTile tile)
        {

            if (tile.IsEmpty())
                yield break;

            GameResult res = new GameResult(tile.storedResult);

            Transform tileTransform = tile.transform;
            GameObject icon;
            TMP_Text text;
            switch (res.GetRoundResult())
            {
                case RoundResult.Blue:
                    icon = _brush.Draw(BrushType.History, BrushColor.Blue);
                    icon.transform.SetParent(tileTransform, false);
                    text = icon.GetComponentInChildren<TMP_Text>();

                    if (text != null)
                        text.text = "D";
                    break;

                case RoundResult.Red:
                    icon = _brush.Draw(BrushType.History, BrushColor.Red);
                    icon.transform.SetParent(tileTransform, false);
                    text = icon.GetComponentInChildren<TMP_Text>();

                    if (text != null)
                        text.text = "T";
                    break;
                    
                case RoundResult.Green:
                    icon = _brush.Draw(BrushType.History, BrushColor.Green);
                    icon.transform.SetParent(tileTransform, false);
                    text = icon.GetComponentInChildren<TMP_Text>();

                    if (text != null)
                        text.text = "T";
                    break;
            }

            if(res.Holds(ResultFlag.PerfectPair))
                _brush.Draw(BrushType.PlayerPair, BrushColor.Blue).transform.SetParent(tileTransform, false);
        }
    }
}