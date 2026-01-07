using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Playmex.Cloth.BetSpaces;
using Playmex.Game.Data;

namespace Playmex.History.Bets
{
    public class BetHistory : MonoBehaviour
    {
        private Stack<BetSpaceFootPrint> _betStack;
        private List<BetSpaceFootPrint> _rebetList;

        private readonly Dictionary<ResultFlag, int> _winBetTypeCount = new();

        private void Start()
        {
            _betStack = new Stack<BetSpaceFootPrint>();
            _rebetList = new List<BetSpaceFootPrint>();
        }

        public void AddBet(BetSpace betSpace, float bet)
        {
            _betStack.Push(new BetSpaceFootPrint(betSpace, bet));
        }


        public void AddWinCount(ResultFlag betType)
        {
            if (betType == ResultFlag.None)
                return;

            if (!_winBetTypeCount.TryAdd(betType, 1))
            {
                _winBetTypeCount[betType]++;
            }
        }

        public ResultFlag GetResultFlag(ushort value)
        {
            if ((value & (ushort)ResultFlag.Dragon) != 0)
                return ResultFlag.Dragon;
            if ((value & (ushort)ResultFlag.Tiger) != 0)
                return ResultFlag.Tiger;

            if ((value & (ushort)ResultFlag.Tie) != 0 && (value & (ushort)ResultFlag.PerfectPair) != 0)
                return ResultFlag.Tie;

            return ResultFlag.None;
        }

        public void RemoveLastBet()
        {
            if (_betStack.Count == 0)
                return;

            var betSpaceFootPrint = _betStack.Pop();

            betSpaceFootPrint.UndoBet();
        }

        public void ClearHistory()
        {
            while (_betStack.Count > 0)
            {
                var betSpaceFootPrint = _betStack.Pop();
                betSpaceFootPrint.UndoBet();
            }
        }

        public void Rebet()
        {
            if (_rebetList.Count == 0)
                return;

            foreach (BetSpaceFootPrint footPrint in _rebetList)
            {
                footPrint.Rebet();
            }
        }

        public void RebetDouble()
        {
            if (_rebetList.Count == 0)
                return;

            foreach (BetSpaceFootPrint footPrint in _rebetList)
            {
                footPrint.DoubleRebet();
            }
        }

        public void PrepareForNextRound()
        {
            _rebetList.Clear();
            List<BetSpace> filter = new List<BetSpace>();
            foreach (var footPrint in _betStack.Where(footPrint => !filter.Contains(footPrint.betSpace)))
            {
                filter.Add(footPrint.betSpace);
                footPrint.UpdateBetAmount();
                _rebetList.Add(footPrint);
            }

            _betStack.Clear();
        }

        public bool HasBet()
        {
            return _betStack.Count > 0;
        }

        public float GetWinRate(ResultFlag resultFlag)
        {
            var count = _winBetTypeCount.GetValueOrDefault(resultFlag, 0);
            return count / (float)_winBetTypeCount.Values.Sum();
        }
    }

    public class BetSpaceFootPrint
    {
        public BetSpace betSpace;
        public float betAmount;

        public BetSpaceFootPrint(BetSpace betSpace, float betAmount)
        {
            this.betSpace = betSpace;
            this.betAmount = betAmount;
        }

        public float UndoBet()
        {
            betSpace.RemoveValue(betAmount);
            return betAmount;
        }

        public void Rebet()
        {
            betSpace.AddValue(betAmount);
        }

        public void DoubleRebet()
        {
            betSpace.AddValue(betAmount * 2);
        }

        public void UpdateBetAmount()
        {
            betAmount = betSpace.value;
        }
    }
}