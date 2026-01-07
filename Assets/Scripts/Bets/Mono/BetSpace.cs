using UnityEngine;
using Playmex.Cloth.Chips;
using Playmex.Game.Resolve;
using Playmex.Game.Data;
using Playmex.Balance;

namespace Playmex.Cloth.BetSpaces
{
    public class BetSpace : MonoBehaviour
    {
        public bool isPlaying => _chipStack.value > 0;
        public float value => _chipStack.value;
        private ClothManager _clothHandler;
        private BalanceManager _balanceHandler;
        private ChipStack _chipStack;
        private IBetSpaceMouseHover _mouseHoverHandler;
        private IPlaceChip _chipMananger;
        private IWinBet _winBet;
        private IClearBet _clearBet;
        private IResolveBet _resolveHandler;
        private ValuePanel _valuePanel;
        public IPlaceChip chipManagerInterface => _chipMananger;
        private bool _isWinningBet;
        public void SetClothHandler(ClothManager cloth) => _clothHandler = cloth;
        public void SetBalanceHandler(BalanceManager balanceHandler) => _balanceHandler = balanceHandler;

        [SerializeField] private GameObject _medal;
        public BetSpace versusBet;
        [SerializeField] private float _maxLocalBet = 1000;

        private void Awake()
        {
            _resolveHandler = GetComponent<IResolveBet>();
            _chipStack = GetComponentInChildren<ChipStack>();
            _mouseHoverHandler = GetComponent<IBetSpaceMouseHover>();
            _winBet = GetComponent<IWinBet>();
            _clearBet = GetComponent<IClearBet>();
            _chipMananger = GetComponent<IPlaceChip>();
            _valuePanel = GetComponentInChildren<ValuePanel>();

            _clearBet.color = _mouseHoverHandler.defaultColor;
        }

        private void Start()
        {
            _valuePanel.ShowBetValue(0);
        }

        public void ShowMedal()
        {
            if (value > 0 && _medal != null)
                _medal.SetActive(true);
        }

        private void OnMouseDown()
        {
            if (!_clothHandler.betsEnabled)
                return;

            if (_clothHandler.selectedValue <= 0)
                return;

            GetComponent<AudioSource>()?.Play();
            AddValue(_clothHandler.selectedValue);
        }

        private void OnMouseEnter()
        {
            if (!_clothHandler.betsEnabled)
                return;
            _mouseHoverHandler.OnMouseEnter();
        }

        private void OnMouseExit()
        {
            if (!_clothHandler.betsEnabled)
                return;
            _mouseHoverHandler.OnMouseExit();
        }

        public float GetWinnings(GameResult rollResult)
        {
            float payout = _resolveHandler.ResolveBet(rollResult);
            float result = _chipStack.value * (1 + payout);
            if (_medal != null)
                _medal.SetActive(false);
            if (result == 0)
            {
                _valuePanel.ShowBetValue(0);
                _clearBet.ChangeColor();
                _valuePanel.loseBetInterface.ChangeColor();
                _isWinningBet = false;
                return 0;
            }

            _chipStack.SetValue(result);

            _winBet.ChangeColor();
            _valuePanel.winBetInterface.ChangeColor();
            _valuePanel.ShowBetValue(result);
            _isWinningBet = true;

            print($"Winnings of {gameObject.name}: {result:C0}");
            return result;
        }

        public void AnimateStack()
        {
            if (!isPlaying)
                return;

            if (_isWinningBet)
            {
                _chipMananger.UpdateChipStack(_chipStack, transform.childCount * Constants.CHIP_SPACING);
                _chipStack.WinAnimation();
            }
            else
            {
                _chipMananger.UpdateChipStack(_chipStack);
                _chipStack.LoseAnimation();
            }
        }

        public void TakeChips()
        {
            if (!isPlaying)
                return;

            if (_isWinningBet)
                _chipStack.Collect();

            _isWinningBet = false;
        }

        public void AddValue(float amount)
        {
            if (!_clothHandler.betLimits.CheckLimit(_balanceHandler.totalBet + amount))
                return;

            if (_chipStack.value + amount > _maxLocalBet)
            {
                _clothHandler.betLimits.ShowLocalBetPanel(_maxLocalBet);
                return;
            }

            if (versusBet != null && versusBet.isPlaying)
            {
                _clothHandler.betLimits.CheckVersus(versusBet.name);
                return;
            }

            if (!_balanceHandler.ChangeBalanceBy(-amount))
                return;

            _chipStack.AddValue(amount);
            _chipMananger.UpdateChipStack(_chipStack);
            _valuePanel.ShowBetValue(_chipStack.value);
            _clothHandler.betHistoryHandler.AddBet(this, amount);

            _clothHandler.ClickFirstBet();
        }

        public void RemoveValue(float amount)
        {
            _chipStack.AddValue(-amount);
            _chipMananger.UpdateChipStack(_chipStack);
            _valuePanel.ShowBetValue(_chipStack.value);
            _balanceHandler.ChangeBalanceBy(amount);
            _balanceHandler.AddBet(-amount);

            if (!_clothHandler.betHistoryHandler.HasBet())
                _clothHandler.Clear();
        }

        public void Clear()
        {
            _valuePanel.ShowBetValue(0);
            _clearBet.ChangeColor();
            _valuePanel.loseBetInterface.ChangeColor();
        }
    }
}