using UnityEngine;
using TMPro;

namespace Playmex.Cloth.BetSpaces
{
    public class ValuePanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text valueText;
        private IWinBet _winBet;
        private IClearBet _loseBet;
        public IWinBet winBetInterface => _winBet;
        public IClearBet loseBetInterface => _loseBet;

        private void Awake()
        {
            _winBet = GetComponent<IWinBet>();
            _loseBet = GetComponent<IClearBet>();

            _loseBet.color = Color.black;
        }
        public void ShowBetValue(float value)
        {
            if (value <= 0)
            {
                panel.SetActive(false);
                return;
            }

            panel.SetActive(true);
            valueText.text = value.ToString("C0");
        }
    }
}
