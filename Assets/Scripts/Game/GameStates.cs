using PTP.Core;

namespace PTP.Game
{
    public interface IGameState : IState
    {
    }

    public interface IInitGameState : IGameState, IEnterableState
    {
    }

    public interface IStartGameState : IGameState, IEnterableState
    {
    }

    public interface IPlayExperienceState : IGameState, IEnterableState
    {
    }

    public interface IQuitGameState : IGameState, IEnterableState
    {
    }
}