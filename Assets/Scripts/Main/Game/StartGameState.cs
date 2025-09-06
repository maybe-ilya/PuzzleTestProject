using PTP.Core;
using PTP.Game;
using UnityEngine;

namespace PTP.Main.Game
{
    internal sealed class StartGameState :
        BaseGameState,
        IStartGameState,
        IExitableState
    {
        private readonly IWindowSystem _windowSystem;
        private readonly ISaveController _saveController;
        private IStartMenuWindow _startMenuWindow;

        public StartGameState(
            IGameController gameController,
            IWindowSystem windowSystem,
            ISaveController saveController)
            : base(gameController)
        {
            _windowSystem = windowSystem;
            _saveController = saveController;
        }

        public void Enter()
        {
            Debug.Log($"Entering {nameof(StartGameState)}");

            _startMenuWindow = _windowSystem.ShowWindow<IStartMenuWindow, StartMenuData>(GetStartMenuData());
            _startMenuWindow.PlayButtonClicked += OnPlayButtonClick;
            _startMenuWindow.QuitButtonClicked += OnQuitButtonClick;
        }

        public void Exit()
        {
            Debug.Log($"Exitting {nameof(StartGameState)}");

            _startMenuWindow.PlayButtonClicked -= OnPlayButtonClick;
            _startMenuWindow.QuitButtonClicked -= OnQuitButtonClick;
            _startMenuWindow.Hide();
            _startMenuWindow = null;
        }

        private void OnPlayButtonClick()
            => GameController.PlayExperience();

        private void OnQuitButtonClick()
            => GameController.QuitGame();

        private StartMenuData GetStartMenuData()
        {
            var mainSaveData = _saveController.GetOrCreateSaveData<MainSaveData>(MainSaveData.NAME);
            return new StartMenuData
            {
                CompletedStagesCount = mainSaveData.CompletedStages
            };
        }
    }
}