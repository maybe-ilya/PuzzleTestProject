namespace PTP.Core
{
    public interface IState
    {
    }

    public interface IEnterableState : IState
    {
        void Enter();
    }

    public interface IEnterableState<in TData> : IState
    {
        void Enter(TData data);
    }

    public interface IExitableState : IState
    {
        void Exit();
    }
}