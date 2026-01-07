using System.Collections;
using Game.Scripts.Cards.Mono;
using UnityEngine;
using Playmex.Cards.Deal;

namespace Playmex.GameLoop
{
    public class DealState : State
    {
        public DealState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.EnableBets(false);
            _stateMachine.SetStateFlag(GameState.Deal);

            if (_stateMachine.stateDebugger.Active)
            {
                var debugCards = _stateMachine.stateDebugger.GetDebugCards();

                _stateMachine.cardDealer.Deal(DealMode.Dragon, debugCards[0]);
                yield return new WaitForSeconds(_stateMachine.gameSettings.dealingTime);
                _stateMachine.cardDealer.Deal(DealMode.Tiger, debugCards[1]);
                yield return new WaitForSeconds(_stateMachine.gameSettings.dealingTime);
            }
            else
            {
                _stateMachine.cardDealer.Deal(DealMode.Dragon);
                yield return new WaitForSeconds(_stateMachine.gameSettings.dealingTime);
                _stateMachine.cardDealer.Deal(DealMode.Tiger);
                yield return new WaitForSeconds(_stateMachine.gameSettings.dealingTime);
            }

            _stateMachine.SetState(new RevealState(_stateMachine));
        }

        public override IEnumerator Exit()
        {
            return base.Exit();
        }
    }
}