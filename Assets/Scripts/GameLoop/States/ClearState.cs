using System.Collections;
using UnityEngine;

namespace Playmex.GameLoop
{
    public class ClearState : State
    {
        public ClearState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.SetStateFlag(GameState.Clear);
            yield return _stateMachine.cardDealer.ResetHands();
            yield return new WaitForSeconds(_stateMachine.gameSettings.newGameWaitTime);
            _stateMachine.ClearCloth();
            if (_stateMachine.stateDebugger != null)
                yield return _stateMachine.stateDebugger.Wait("End");
            _stateMachine.SetState(new IdleState(_stateMachine));
        }
    }
}