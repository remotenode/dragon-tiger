using UnityEngine;

namespace Playmex.GameLoop
{
    public abstract class StateMachine : MonoBehaviour
    {
        protected State _state;
        public State currentState => _state;

        public virtual void SetState(State state)
        {
            if (_state != null)
            {
                StartCoroutine(_state.Exit());
            }
            _state = state;
            StartCoroutine(_state.Enter());
        }
    }
}
