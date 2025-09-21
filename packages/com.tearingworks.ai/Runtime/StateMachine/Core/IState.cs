namespace Tearingworks.AI.StateMachine.Core
{
    using System;

    public interface IState
    {
        string Id { get; }
        IStateHost Host { get; set; }

        void OnEnter();
        void OnExit();
        void OnUpdate();
        void Bind(IStateHost host) => Host = host;
    }
}