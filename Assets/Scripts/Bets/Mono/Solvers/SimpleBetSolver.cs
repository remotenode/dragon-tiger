using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Resolve
{
    public class SimpleBetSolver : BetSolver
    {
        [SerializeField] protected bool halfOnTie;

        public override float ResolveBet(GameResult gameResult)
        {
            if (gameResult.Holds(_resultFlag))
                return _payout;
            if (halfOnTie && (gameResult.Holds(ResultFlag.Tie) || gameResult.Holds(ResultFlag.PerfectPair)))
                return -0.5f;

            return -1;
        }
    }
}