using System.Collections;

namespace Playmex.GameLoop
{
    public abstract class State
    {
        protected GameManager _stateMachine;
        public State(GameManager stateMachine)
        {
            _stateMachine = stateMachine;
        }
        public virtual IEnumerator Enter()
        {
            yield break;
        }
        public virtual IEnumerator Exit()
        {
            yield break;
        }
    }
}