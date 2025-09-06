using PTP.Core;
using PTP.Game;
using UnityEngine;

namespace PTP.Main.Game
{
    internal sealed class PlayExperienceState :
        BaseGameState,
        IPlayExperienceState,
        IExitableState
    {
        private readonly IExperience _experience;
        private readonly IExperienceStageDataProvider _stageDataProvider;
        private readonly IExperienceStageResultProcessor _stageResultProcessor;
        private readonly IWindowSystem _windowSystem;
        private IStageCompleteWindow _stageCompleteWindow;

        public PlayExperienceState(IGameController gameController,
            IExperience experience,
            IExperienceStageDataProvider stageDataProvider,
            IExperienceStageResultProcessor stageResultProcessor,
            IWindowSystem windowSystem)
            : base(gameController)
        {
            _experience = experience;
            _stageDataProvider = stageDataProvider;
            _stageResultProcessor = stageResultProcessor;
            _windowSystem = windowSystem;
        }

        public void Enter()
        {
            Debug.Log($"Entering {nameof(PlayExperienceState)}");

            _experience.OnStageComplete += OnStageComplete;
            LaunchExperience();
        }

        public void Exit()
        {
            Debug.Log($"Exiting {nameof(PlayExperienceState)}");

            HideStageCompleteWindow();

            _experience.Dismiss();
            _experience.OnStageComplete -= OnStageComplete;
        }

        private void LaunchExperience()
        {
            HideStageCompleteWindow();

            var newStageData = _stageDataProvider.GetNextStageData();
            _experience.Launch(newStageData);
        }

        private void OnStageComplete(IStageCompleteData data)
        {
            ShowStageCompleteWindow(data);
        }

        private void ShowStageCompleteWindow(IStageCompleteData data)
        {
            HideStageCompleteWindow();

            _stageResultProcessor.Process(data);

            _stageCompleteWindow = _windowSystem.ShowWindow<IStageCompleteWindow, StageCompleteWindowData>(
                new StageCompleteWindowData
                {
                    StageCompleteData = data
                });

            _stageCompleteWindow.StartMenuButtonClick += OnStartMenuButtonClick;
            _stageCompleteWindow.NextStageButtonClick += OnNextStageButtonClick;
        }

        private void HideStageCompleteWindow()
        {
            if (_stageCompleteWindow == null)
            {
                return;
            }

            _stageCompleteWindow.StartMenuButtonClick -= OnStartMenuButtonClick;
            _stageCompleteWindow.NextStageButtonClick -= OnNextStageButtonClick;
            _stageCompleteWindow.Hide();
            _stageCompleteWindow = null;
        }

        private void OnStartMenuButtonClick()
            => GameController.StartGame();

        private void OnNextStageButtonClick()
            => LaunchExperience();
    }
}