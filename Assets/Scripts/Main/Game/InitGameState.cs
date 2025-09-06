using PTP.Core;
using PTP.Game;
using UnityEngine;

namespace PTP.Main.Game
{
    internal sealed class InitGameState : BaseGameState, IInitGameState
    {
        private readonly ISaveController _saveController;

        public InitGameState(
            IGameController gameController,
            ISaveController saveController
        ) : base(gameController)
        {
            _saveController = saveController;
        }

        public void Enter()
        {
            Debug.Log("Initializing Game");

            Init();
            GameController.StartGame();
        }

        private void Init()
        {
            _saveController.Load();
        }
    }
}