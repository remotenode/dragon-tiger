using Playmex.Cards;
using Playmex.Cards.Deal;
using Playmex.Cloth;
using Playmex.Cloth.BetSpaces;
using Playmex.UI;
using Playmex.Game.Data;
using Playmex.Balance;
using Playmex.Audio;
using System;
using System.Linq;
using Game.Scripts.Cards.Mono;
using Playmex.Game.Roads;
using Playmex.History.Bets;
using UnityEngine;

namespace Playmex.GameLoop
{
    public enum GameState
    {
        None,
        Idle,
        Betting,
        Deal,
        Reveal,
        Result,
        Clear
    }

    public class GameManager : StateMachine
    {
        [System.Serializable]
        public struct GameSettings
        {
            public float placeBetTime;
            public float dealingTime;
            public float revealTime;
            public float resultWaitTime;
            public float takeChipsAwaitTime;
            public float newGameWaitTime;
        }

        private State _lastState;
        public UIHandler uiHandler;
        private Deck _deck;
        private BalanceManager _balanceHandler;
        private BetHistory _betHistory;

        public RoadsManager roadsManager;

        [UnityEngine.Space(5)] public GameSettings gameSettings;

        [UnityEngine.Space(10)] public CardDealer cardDealer;
        public ClothManager clothHandler { get; private set; }

        private GameState _stateFlag;
        public event Action<GameState> OnStateChanged;
        public AudioManager audioManager;
        public PlayerLogger playerLogger;
        public static bool isGameStarted { get; private set; }

        public StateDebugger stateDebugger;
        public BetHistory BetHistory => _betHistory;

        private void Awake()
        {
            _balanceHandler = GetComponentInChildren<BalanceManager>();
            _betHistory = GetComponentInChildren<BetHistory>();
            clothHandler = GetComponentInChildren<ClothManager>();
            uiHandler = GetComponentInChildren<UIHandler>();
        }

        private void OnEnable()
        {
            clothHandler.OnFirstBet += FirstBet;
            clothHandler.OnStopBet += SetIdleState;
        }

        private void OnDisable()
        {
            clothHandler.OnFirstBet -= FirstBet;
            clothHandler.OnStopBet -= SetIdleState;
        }

        private void Start()
        {
            foreach (var betSpace in clothHandler.betSpaces)
            {
                betSpace.SetBalanceHandler(_balanceHandler);
            }

            SetState(new IdleState(this));
        }

        public void SetIdleState()
        {
            SetState(new IdleState(this));
        }

        public void StartDeal()
        {
            if (_stateFlag == GameState.Idle)
            {
                SetState(new DealState(this));
            }
        }

        private void FirstBet()
        {
            if (_stateFlag == GameState.Idle)
            {
                SetState(new BettingState(this));
            }
        }

        public void EnableBets(bool enable)
        {
            clothHandler.betsEnabled = enable;
            uiHandler.ShowChips(enable);
            uiHandler.EnableButtons(enable);
        }

        public void PrepareRebet()
        {
            clothHandler.betHistoryHandler.PrepareForNextRound();
        }

        public override void SetState(State state)
        {
            Debug.Log($"SetState: {state}");
            _lastState = state;
            base.SetState(state);
        }

        public void SetStateFlag(GameState flag)
        {
            _stateFlag = flag;
            isGameStarted = _stateFlag > GameState.Betting;
            OnStateChanged?.Invoke(flag);
        }

        public void AwardWinnings(GameResult result)
        {
            var winnings = clothHandler.betSpaces.Sum(betSpace => betSpace.GetWinnings(result));

            if (winnings > 0)
            {
                audioManager.PlayWinSound();
                _balanceHandler.ChangeBalanceBy(winnings);
            }
            else
            {
                _balanceHandler.UpdateBalanceDisplay();
            }

            _balanceHandler.ResetBet();
            if (winnings == 0)
                uiHandler.SetBetText(0);
            else
                uiHandler.SetLastWin(winnings);
            uiHandler.ShowOutcome(result, winnings);
        }

        public void AnimateChips()
        {
            foreach (var betSpace in clothHandler.betSpaces)
            {
                betSpace.AnimateStack();
            }
        }

        public void TakeChips()
        {
            foreach (var betSpace in clothHandler.betSpaces)
            {
                betSpace.TakeChips();
            }
        }

        public void ClearCloth()
        {
            clothHandler.Clear();
        }
    }
}