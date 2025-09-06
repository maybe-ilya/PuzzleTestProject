using System;
using PTP.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PTP.UI
{
    internal sealed class StartMenuWindow :
        BaseWindow,
        IStartMenuWindow
    {
        [Header("Buttons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _quitButton;

        [Header("Stage Counter")]
        [SerializeField] private TMP_Text _stagesCounter;
        [SerializeField] private string _stageCounterFormat;

        public event Action PlayButtonClicked;
        public event Action QuitButtonClicked;

        public void Configure(StartMenuData data)
        {
            _stagesCounter.text = string.Format(_stageCounterFormat, data.CompletedStagesCount);
        }

        protected override void OnShow()
        {
            base.OnShow();
            _playButton.onClick.AddListener(OnPlayButtonClick);
            _quitButton.onClick.AddListener(OnQuitButtonClick);
        }

        protected override void OnHide()
        {
            base.OnHide();
            _playButton.onClick.RemoveListener(OnPlayButtonClick);
            _quitButton.onClick.RemoveListener(OnQuitButtonClick);
        }

        private void OnPlayButtonClick()
            => PlayButtonClicked?.Invoke();

        private void OnQuitButtonClick()
            => QuitButtonClicked?.Invoke();
    }
}