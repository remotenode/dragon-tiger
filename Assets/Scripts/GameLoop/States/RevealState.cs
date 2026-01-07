using System.Collections;
using Game.Scripts.Cards.Mono;
using UnityEngine;
using Playmex.Cards.Deal;

namespace Playmex.GameLoop
{
    public class RevealState : State
    {
        public RevealState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            _stateMachine.SetStateFlag(GameState.Reveal);

            yield return _stateMachine.cardDealer.RevealCards(_stateMachine.gameSettings.revealTime);
            yield return new WaitForSeconds(_stateMachine.gameSettings.resultWaitTime);

            _stateMachine.SetState(new ResultState(_stateMachine));
        }
    }
}