using System.Collections;

namespace Playmex.GameLoop
{
    public class IdleState : State
    {
        public IdleState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.clothHandler.OpenCloth(true);
            _stateMachine.uiHandler.timerObject.SetActive(false);
            _stateMachine.SetStateFlag(GameState.Idle);
            _stateMachine.uiHandler.HideOutcome();
            if (_stateMachine.stateDebugger != null)
                _stateMachine.stateDebugger.stateText.text = "State: Idle";
            _stateMachine.EnableBets(true);
            return base.Enter();
        }
    }
}