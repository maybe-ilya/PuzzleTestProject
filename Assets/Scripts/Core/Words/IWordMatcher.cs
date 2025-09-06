namespace PTP.Core
{
    public interface IWordMatcher
    {
        IWordMatcherSettings Settings { get; }
        void SetWordsToMatch(string[] words);
        bool CanPlaceWordBlock(WordBlock block, int wordIndex, int position);
        void PlaceWordBlock(WordBlock block, int wordIndex, int position);
        void RemoveWordBlock(WordBlock block, int wordIndex, int position);
        bool AreAllWordsMatched();
        string[] GetMatchedWordsInOrder();
    }
}