namespace Tearingworks.AI.StateMachine.Core
{
    public interface IStateHost
    {
        void RequestChange(string stateId);
        void RequestChange(IState state);

        bool ChangeImmediate(string stateId);
        bool ChangeImmediate(IState state);
    }
}