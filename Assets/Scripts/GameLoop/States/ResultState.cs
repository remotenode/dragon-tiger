using System.Collections;
using Playmex.Game.Data;
using UnityEngine;

namespace Playmex.GameLoop
{
    public class ResultState : State
    {
        public ResultState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.SetStateFlag(GameState.Result);
            _stateMachine.PrepareRebet();
            var res = _stateMachine.cardDealer.BuildResult();

            yield return new WaitForSeconds(_stateMachine.gameSettings.resultWaitTime);
            
            var resultFlag = _stateMachine.BetHistory.GetResultFlag(res.result);
            _stateMachine.BetHistory.AddWinCount(resultFlag);

            _stateMachine.clothHandler._dragonPercentage.SetPercentage(
                _stateMachine.BetHistory.GetWinRate(ResultFlag.Dragon));
            _stateMachine.clothHandler._tigerPercentage.SetPercentage(
                _stateMachine.BetHistory.GetWinRate(ResultFlag.Tiger));
            _stateMachine.clothHandler._tiePercentage.SetPercentage(
                _stateMachine.BetHistory.GetWinRate(ResultFlag.Tie));

            _stateMachine.roadsManager.UpdateRoads(res);

            _stateMachine.AwardWinnings(res);
            yield return new WaitForSeconds(_stateMachine.gameSettings.takeChipsAwaitTime);

            _stateMachine.AnimateChips();
            yield return new WaitForSeconds(_stateMachine.gameSettings.takeChipsAwaitTime);
            _stateMachine.TakeChips();


            _stateMachine.SetState(new ClearState(_stateMachine));
        }
    }
}