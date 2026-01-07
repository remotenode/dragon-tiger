using Playmex.Game.Data;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Playmex.History.Roll
{
    public class RollColumn : MonoBehaviour
    {
        [SerializeField] private TMP_Text[] _diceTexts;
        [SerializeField] private Image _outcomeImage;


        public void SetResult(GameResult result, HistoryColors historyColors)
        {
            // for (int i = 0; i < 3; i++)
            // {
            //     _diceTexts[i].text = result.Dice[i].ToString("0");
            // }

            // if (result.IsBig)
            //     _outcomeImage.color = historyColors.bigColor;
            // else if (result.IsSmall)
            //     _outcomeImage.color = historyColors.smallColor;
            // else
            //     _outcomeImage.color = historyColors.defaultColor;

            // _outcomeImage.GetComponentInChildren<TMP_Text>().text = result.Roll.ToString("0");
        }
    }
}