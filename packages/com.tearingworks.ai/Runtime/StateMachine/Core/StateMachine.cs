namespace Tearingworks.AI.StateMachine.Core
{
    public class StateMachine : IStateHost
    {

        private IState _currentState;
        private IState[] _states;

        public StateMachine(IState initialState, IState[] states)
        {
            _states = states;
            foreach (var state in _states)
            {
                state.Bind(this);
            }
            ChangeImmediate(initialState);
        }

        public void RequestChange(string stateId)
        {
        }

        public void RequestChange(IState state)
        {
        }

        public bool ChangeImmediate(string stateId)
        {
            return true;
        }

        public bool ChangeImmediate(IState state)
        {
            return true;
        }
    }
}