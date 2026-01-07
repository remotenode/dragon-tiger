using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.Game.Resolve
{
    public abstract class BetSolver : MonoBehaviour, IResolveBet
    {
        [SerializeField] protected float _payout = -1;
        [SerializeField] protected ResultFlag _resultFlag = ResultFlag.Dragon;

        public abstract float ResolveBet(GameResult gameResult);
    }
}