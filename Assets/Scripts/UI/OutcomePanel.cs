using UnityEngine;
using UnityEngine.UI;
using JV.Utils.UI;
using Playmex.Game.Data;
using TMPro;

namespace Playmex.UI
{
    public class OutcomePanel : MonoBehaviour
    {
        public Color playerColor = Color.blue;
        public Color bankerColor = Color.red;
        public Color tieColor = Color.green;
        private IUIActivation _onActivation;
        [SerializeField] private TMP_Text _outcomeText;
        [SerializeField] private TMP_Text _winningsText;
        [SerializeField] private Image _background;

        private void Awake()
        {
            _onActivation = GetComponent<IUIActivation>();
            _onActivation.Init();
        }

        public void ShowOutcome(GameResult res, float winnings)
        {
            string outcome = "";
            _winningsText.text = "";
            if (res.GetRoundResult() == RoundResult.Blue)
            {
                outcome = "Dragon Wins";
                _background.color = playerColor;
            }
            else if (res.GetRoundResult() == RoundResult.Red)
            {
                outcome = "Tiger Wins";
                _background.color = bankerColor;
            }
            else if (res.GetRoundResult() == RoundResult.Green)
            {
                outcome = "Tie";
                _background.color = tieColor;
            }

            _outcomeText.text = outcome;
            if (winnings > 0)
                _winningsText.text = $"{winnings:C}";
            _onActivation.SetActive(true);
        }

        public void HideOutcome()
        {
            _onActivation.SetActive(false);
        }
    }
}