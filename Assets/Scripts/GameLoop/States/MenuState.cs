using System.Collections;
using UnityEngine;

namespace Playmex.GameLoop
{
    public class MenuState : State
    {
        public MenuState(GameManager stateMachine) : base(stateMachine)
        {
        }

        public override IEnumerator Enter()
        {
            Debug.Log("Enter MenuState");
            return base.Enter();
        }

        public override IEnumerator Exit()
        {
            Debug.Log("Exit MenuState");
            return base.Exit();
        }
    }
}