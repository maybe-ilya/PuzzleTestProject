using System;
using System.Collections.Generic;
using PTP.Core;
using PTP.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PTP.MatchWordBlocks.UI
{
    public sealed class MatchWordBlocksWindow :
        BaseWindow,
        IMatchWordBlocksWindow,
        IWordFieldEventReceiver
    {
        [Header("Properties")]
        [SerializeField]
        private RectTransform _wordFieldsRoot;

        [SerializeField]
        private RectTransform _wordBlocksRoot;

        [SerializeField]
        private RectTransform _wordBlockDragRoot;

        [SerializeField]
        private ScrollRect _wordBlocksScrollRect;
        
        [Header("Prefabs")]
        [SerializeField]
        private WordFieldView _wordFieldPrefab;

        [SerializeField]
        private WordBlockView _wordBlockPrefab;

        private readonly List<WordFieldView> _spawnedWordFields = new();
        private readonly List<WordBlockView> _spawnedWordBlockViews = new();

        public event Action<WordBlockEventData> OnWordBlockPlaced;
        public event Action<WordBlockEventData> OnWordBlockRemoved;

        public void Configure(MatchWordBlocksWindowData data)
        {
            ClearSpawnedObjects();
            SpawnWordFieldViews(data.WordCount, data.WordSize);
            SpawnWordBlockViews(data.WordBlocks);
        }

        protected override void OnShow()
        {
            base.OnShow();
            _wordBlocksScrollRect.horizontalNormalizedPosition = 0;
        }

        private void ClearSpawnedObjects()
        {
            foreach (var wordBlock in _spawnedWordBlockViews)
            {
                Destroy(wordBlock.gameObject);
            }

            _spawnedWordBlockViews.Clear();

            foreach (var wordField in _spawnedWordFields)
            {
                Destroy(wordField.gameObject);
            }

            _spawnedWordFields.Clear();
        }

        private void SpawnWordFieldViews(int wordCount, int wordSize)
        {
            for (var index = 0; index < wordCount; index++)
            {
                var newWordField = Instantiate(_wordFieldPrefab, _wordFieldsRoot);
                newWordField.Setup(this, index, wordSize);
                _spawnedWordFields.Add(newWordField);
            }
        }

        private void SpawnWordBlockViews(WordBlock[] wordBlocks)
        {
            foreach (var wordBlock in wordBlocks)
            {
                var newWordBlockView = Instantiate(_wordBlockPrefab, _wordBlocksRoot);
                newWordBlockView.Setup(wordBlock, _wordBlockDragRoot, _wordBlocksRoot);
                _spawnedWordBlockViews.Add(newWordBlockView);
            }
        }

        void IWordFieldEventReceiver.PlaceWordBlock(WordBlock wordBlock, int wordIndex, int position)
            => OnWordBlockPlaced?.Invoke(new WordBlockEventData
            {
                WordBlock = wordBlock,
                WordIndex = wordIndex,
                WordPosition = position
            });

        void IWordFieldEventReceiver.RemoveWordBlock(WordBlock wordBlock, int wordIndex, int position)
            => OnWordBlockRemoved?.Invoke(new WordBlockEventData
            {
                WordBlock = wordBlock,
                WordIndex = wordIndex,
                WordPosition = position
            });
    }
}