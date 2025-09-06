namespace PTP.Core
{
    public interface IStateMachine<in TBaseState> where TBaseState : IState
    {
        void SwitchState<TState>() where TState : IEnterableState, TBaseState;
        void SwitchState<TState, TData>(TData data) where TState : IEnterableState<TData>, TBaseState;
    }
}