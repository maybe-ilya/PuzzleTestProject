using PTP.Core;
using PTP.Game;

namespace PTP.Main.Game
{
    internal abstract class BaseGameState : IGameState
    {
        protected readonly IGameController GameController;

        protected BaseGameState(IGameController gameController)
        {
            GameController = gameController;
        }
    }
}