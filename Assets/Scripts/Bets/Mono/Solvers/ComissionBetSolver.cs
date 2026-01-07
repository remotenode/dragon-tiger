using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Resolve
{
    public class ComissionBetSolver : BetSolver
    {
        [SerializeField, Range(0, 1f)] private float _comission = 0;

        public override float ResolveBet(GameResult gameResult)
        {
            if (_comission > 0)
                return _payout - _comission;

            if (gameResult.Holds(_resultFlag))
                return _payout;

            return -1;
        }
    }
}