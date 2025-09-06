using System;
using PTP.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PTP.UI
{
    public sealed class StageCompleteWindow : BaseWindow, IStageCompleteWindow
    {
        [Header("Buttons")]
        [SerializeField]
        private Button _startMenuButton;

        [SerializeField]
        private Button _nextStageButton;

        [Header("Visuals")]
        [SerializeField]
        private GameObject _stageSuccededHeader;

        [SerializeField]
        private GameObject _stageFailedHeader;

        [SerializeField]
        private TMP_Text _messageText;

        public event Action StartMenuButtonClick;
        public event Action NextStageButtonClick;

        public void Configure(StageCompleteWindowData data)
        {
            UpdateHeaders(data.StageCompleteData.State == StageState.Succeeded);
            SetMessage(data.StageCompleteData.GetMessage());
        }

        protected override void OnShow()
        {
            base.OnShow();
            _startMenuButton.onClick.AddListener(OnStartMenuButtonClick);
            _nextStageButton.onClick.AddListener(OnNextStageButtonClick);
        }

        protected override void OnHide()
        {
            base.OnHide();
            _startMenuButton.onClick.RemoveListener(OnStartMenuButtonClick);
            _nextStageButton.onClick.RemoveListener(OnNextStageButtonClick);
        }

        private void UpdateHeaders(bool succeeded)
        {
            _stageSuccededHeader.SetActive(succeeded);
            _stageFailedHeader.SetActive(!succeeded);
        }

        private void SetMessage(string message)
            => _messageText.text = message;

        private void OnStartMenuButtonClick()
            => StartMenuButtonClick?.Invoke();

        private void OnNextStageButtonClick()
            => NextStageButtonClick?.Invoke();
    }
}