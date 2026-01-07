using System;
using System.Collections;
using UnityEngine;

namespace Playmex.GameLoop
{
    public class BettingState : State
    {
        private Coroutine _timer;

        public BettingState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.SetStateFlag(GameState.Betting);
            _stateMachine.uiHandler.timerObject.SetActive(true);

            _stateMachine.uiHandler.timer.StartTimer(_stateMachine.gameSettings.placeBetTime,
                () => { _stateMachine.EnableBets(false); },
                () => { _stateMachine.SetState(new DealState(_stateMachine)); });


            yield break;
        }

        public override IEnumerator Exit()
        {
            _stateMachine.uiHandler.timer.StopTimer();
            _stateMachine.clothHandler.OpenCloth(false);
            return base.Exit();
        }

        private IEnumerator StartTimer(Action action)
        {
            yield return new WaitForSeconds(_stateMachine.gameSettings.placeBetTime);
            _stateMachine.EnableBets(false);
        }
    }
}