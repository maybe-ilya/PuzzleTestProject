using System;
using PTP.Core;

namespace PTP.MatchWordBlocks
{
    public struct MatchWordBlocksWindowData
    {
        public int WordCount;
        public int WordSize;
        public WordBlock[] WordBlocks;
    }

    public struct WordBlockEventData
    {
        public WordBlock WordBlock;
        public int WordIndex;
        public int WordPosition;
    }

    public interface IMatchWordBlocksWindow : IConfigurableWindow<MatchWordBlocksWindowData>
    {
        public event Action<WordBlockEventData> OnWordBlockPlaced;
        public event Action<WordBlockEventData> OnWordBlockRemoved;
    }
}