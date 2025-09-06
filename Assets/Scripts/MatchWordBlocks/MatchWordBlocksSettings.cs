using PTP.Core;
using UnityEngine;

namespace PTP.MatchWordBlocks
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT + nameof(MatchWordBlocksSettings))]
    public sealed class MatchWordBlocksSettings : ScriptableObject,
        IWordMatcherSettings,
        IWordSplitterSettings
    {
        [SerializeField]
        private int _stageWordCount;

        [SerializeField]
        private int _stageWordCharacterCount;

        [SerializeField]
        private int _minWordBlockSize;

        [SerializeField]
        private int _maxWordBlockSize;

        public int StageWordCount => _stageWordCount;
        public int StageWordCharacterCount => _stageWordCharacterCount;
        public int MinWordBlockSize => _minWordBlockSize;
        public int MaxWordBlockSize => _maxWordBlockSize;
    }
}