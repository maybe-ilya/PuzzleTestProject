using System.Text;
using PTP.Core;

namespace PTP.MatchWordBlocks
{
    public sealed class MatchWordBlocksStageCompleteData : IStageCompleteData
    {
        private readonly string _source;
        private readonly int _stageId;
        private readonly StageState _state;
        private readonly string[] _matchedWordsInOrder;

        public MatchWordBlocksStageCompleteData(
            string source,
            int stageId,
            StageState state,
            string[] matchedWordsInOrder)
        {
            _source = source;
            _stageId = stageId;
            _state = state;
            _matchedWordsInOrder = matchedWordsInOrder;
        }

        public string Source => _source;
        public int StageId => _stageId;
        public StageState State => _state;

        public string GetMessage()
        {
            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("Matched words:");

            foreach (var matchedWord in _matchedWordsInOrder)
            {
                messageBuilder.AppendLine(matchedWord);
            }

            return messageBuilder.ToString();
        }
    }
}