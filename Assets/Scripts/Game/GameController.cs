using PTP.Core;

namespace PTP.Game
{
    public sealed class GameController :
        IGameEntryPoint,
        IGameController
    {
        private readonly IStateMachine<IGameState> _stateMachine;

        public GameController(IStateMachine<IGameState> stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Launch()
            => _stateMachine.SwitchState<IInitGameState>();

        public void StartGame()
            => _stateMachine.SwitchState<IStartGameState>();

        public void PlayExperience()
            => _stateMachine.SwitchState<IPlayExperienceState>();

        public void QuitGame()
            => _stateMachine.SwitchState<IQuitGameState>();
    }
}