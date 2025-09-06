using System;
using PTP.Core;

namespace PTP.MatchWordBlocks
{
    public sealed class MatchWordsBlocksExperience : IExperience
    {
        private readonly IWindowSystem _windowSystem;
        private readonly IWordMatcher _wordMatcher;
        private readonly IWordSplitter _wordSplitter;

        private StageLaunchData _stageLaunchData;
        private IMatchWordBlocksWindow _matchWordBlocksWindow;

        public MatchWordsBlocksExperience(
            IWindowSystem windowSystem,
            IWordMatcher wordMatcher,
            IWordSplitter wordSplitter)
        {
            _windowSystem = windowSystem;
            _wordMatcher = wordMatcher;
            _wordSplitter = wordSplitter;
        }

        public StageState StageState { get; private set; }
        public event Action<IStageCompleteData> OnStageComplete;

        public void Launch(StageLaunchData stageLaunchData)
        {
            _stageLaunchData = stageLaunchData;

            var targetWords = stageLaunchData.Stage.TargetWords;
            _wordMatcher.SetWordsToMatch(targetWords);
            var blocks = _wordSplitter.SplitWords(targetWords);

            var windowData = new MatchWordBlocksWindowData
            {
                WordCount = _wordMatcher.Settings.StageWordCount,
                WordSize = _wordMatcher.Settings.StageWordCharacterCount,
                WordBlocks = blocks
            };
            _matchWordBlocksWindow =
                _windowSystem.ShowWindow<IMatchWordBlocksWindow, MatchWordBlocksWindowData>(windowData);

            StartReceivingWindowInput();
            StageState = StageState.InProgress;
        }

        public void Dismiss()
        {
            StopReceivingWindowInput();
        }

        private void StartReceivingWindowInput()
        {
            if (_matchWordBlocksWindow == null)
            {
                return;
            }

            _matchWordBlocksWindow.OnWordBlockPlaced += OnWordBlockPlaced;
            _matchWordBlocksWindow.OnWordBlockRemoved += OnWordBlockRemoved;
        }

        private void StopReceivingWindowInput()
        {
            if (_matchWordBlocksWindow == null)
            {
                return;
            }

            _matchWordBlocksWindow.OnWordBlockPlaced -= OnWordBlockPlaced;
            _matchWordBlocksWindow.OnWordBlockRemoved -= OnWordBlockRemoved;
        }

        private void OnWordBlockPlaced(WordBlockEventData data)
        {
            _wordMatcher.PlaceWordBlock(data.WordBlock, data.WordIndex, data.WordPosition);

            if (_wordMatcher.AreAllWordsMatched())
            {
                Finish();
            }
        }

        private void OnWordBlockRemoved(WordBlockEventData data)
        {
            _wordMatcher.RemoveWordBlock(data.WordBlock, data.WordIndex, data.WordPosition);
        }

        private void Finish()
        {
            StageState = StageState.Succeeded;
            StopReceivingWindowInput();
            OnStageComplete?.Invoke(new MatchWordBlocksStageCompleteData(
                _stageLaunchData.Source,
                _stageLaunchData.Id,
                StageState, _wordMatcher.GetMatchedWordsInOrder()));
        }
    }
}