using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PTP.MatchWordBlocks.UI
{
    [RequireComponent(typeof(GameWordScaler))]
    internal sealed class WordFieldView :
        MonoBehaviour,
        IDropHandler
    {
        [SerializeField]
        private GameWordScaler _gameWordScaler;

        private int _index;
        private IWordFieldEventReceiver _eventReceiver;

        private readonly Dictionary<WordBlockView, int> _blockPositions = new();
        private WordBlockView[] _blocksByCells = Array.Empty<WordBlockView>();

        private RectTransform rectTransform => transform as RectTransform;

        private float CharacterSize
            => rectTransform.sizeDelta.x / _gameWordScaler.CharacterCount;

        public void Setup(IWordFieldEventReceiver eventReceiver, int index, int wordSize)
        {
            _eventReceiver = eventReceiver;
            _index = index;
            _gameWordScaler.SetCharacterCount(wordSize);

            _blockPositions.Clear();
            Array.Resize(ref _blocksByCells, wordSize);
            Array.Clear(_blocksByCells, 0, _blocksByCells.Length);
        }

        void IDropHandler.OnDrop(PointerEventData eventData)
        {
            Debug.LogWarning($"Dropped {eventData.pointerDrag.name}");

            var (blockViewFound, wordBlockView, blockPosition) = GetWordBlockViewData(eventData);

            if (!blockViewFound || !CanPlaceBlock(wordBlockView, blockPosition))
            {
                return;
            }

            if (!wordBlockView.IsFree)
            {
                wordBlockView.Owner.RemoveBlock(wordBlockView);
            }

            PlaceBlock(wordBlockView, blockPosition);
        }

        private (bool, WordBlockView, int) GetWordBlockViewData(PointerEventData eventData)
        {
            if (!eventData.pointerDrag.TryGetComponent<WordBlockView>(out var wordBlockView))
            {
                return (false, null, 0);
            }

            var wordBlockScreenPoint =
                RectTransformUtility.WorldToScreenPoint(null, wordBlockView.RectTransform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform,
                wordBlockScreenPoint,
                null,
                out var wordBlockLocalPoint);
            wordBlockLocalPoint /= CharacterSize;
            var wordBlockPosition = Mathf.FloorToInt(wordBlockLocalPoint.x);
            wordBlockPosition = Mathf.Clamp(wordBlockPosition, 0, _gameWordScaler.CharacterCount - 1);

            return (true, wordBlockView, wordBlockPosition);
        }

        private bool CanPlaceBlock(WordBlockView blockView, int blockPosition)
        {
            var blockSize = blockView.BlockSize;
            var freePositions = 0;
            for (var index = blockPosition;
                 index < _blocksByCells.Length && index < blockPosition + blockSize;
                 index++)
            {
                var checkBlock = _blocksByCells[index];
                freePositions += checkBlock == null || checkBlock == blockView ? 1 : 0;
            }

            return freePositions == blockSize;
        }

        private void PlaceBlock(WordBlockView blockView, int blockPosition)
        {
            _blockPositions[blockView] = blockPosition;

            for (var index = blockPosition; index < blockPosition + blockView.BlockSize; ++index)
            {
                _blocksByCells[index] = blockView;
            }

            blockView.RectTransform.SetParent(rectTransform, false);
            blockView.RectTransform.anchoredPosition = blockPosition * CharacterSize * Vector2.right;

            blockView.Owner = this;

            _eventReceiver.PlaceWordBlock(blockView.WordBlock, _index, blockPosition);
        }

        public void RemoveBlock(WordBlockView blockView)
        {
            if (!_blockPositions.Remove(blockView, out var blockPosition))
            {
                return;
            }

            for (var index = blockPosition; index < blockPosition + blockView.BlockSize; ++index)
            {
                _blocksByCells[index] = null;
            }

            blockView.RectTransform.SetParent(null, false);

            blockView.Owner = null;

            _eventReceiver.RemoveWordBlock(blockView.WordBlock, _index, blockPosition);
        }

#if UNITY_EDITOR
        private void Reset()
        {
            _gameWordScaler = GetComponent<GameWordScaler>();
        }
#endif
    }
}