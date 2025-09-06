using PTP.Core;

namespace PTP.MatchWordBlocks.UI
{
    internal interface IWordFieldEventReceiver
    {
        void PlaceWordBlock(WordBlock wordBlock, int wordIndex, int position);
        void RemoveWordBlock(WordBlock wordBlock, int wordIndex, int position);
    }
}