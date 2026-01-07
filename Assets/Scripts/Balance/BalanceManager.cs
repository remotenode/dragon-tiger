using UnityEngine;

namespace Playmex.Balance
{
    public class BalanceManager : MonoBehaviour
    {
        private static float _balance;
        private static float _totalBet;
        [SerializeField] private BalanceDisplayer _balanceDisplayer;
        public float balance => _balance;
        public float totalBet => _totalBet;
        [SerializeField] private UI.UIHandler _uiHandler;

        private void Start()
        {
            ChangeBalanceBy(PlayerPrefs.GetFloat("Balance", 0));
        }

        public void AddBet(float bet)
        {
            _totalBet += bet;
            _uiHandler.SetBetText(_totalBet);
        }
        public void ResetBet()
        {
            _totalBet = 0;
        }
        public bool ChangeBalanceBy(float value)
        {
            if (value < 0)
            {
                if (_balance + value < 0)
                {
                    return false;
                }
            }
            else if (value == 0)
                return false;

            _balance += value;

            if (value < 0)
                AddBet(-value);


            ClampBalance();
            UpdateBalanceDisplay();

            return true;
        }
        public void SetBalance(float value)
        {
            _balance = value;
            ClampBalance();
            UpdateBalanceDisplay();
        }
        public void UpdateBalanceDisplay()
        {
            _balanceDisplayer.ChangeText(_balance);
        }
        private void ClampBalance()
        {
            if (_balance < 0)
                _balance = 0;

            PlayerPrefs.SetFloat("Balance", _balance);
        }
    }
}