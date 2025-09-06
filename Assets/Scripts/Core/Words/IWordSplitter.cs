namespace PTP.Core
{
    public interface IWordSplitter
    {
        IWordSplitterSettings Settings { get; }
        WordBlock[] SplitWords(string[] words);
    }
}