namespace PTP.Core
{
    public interface IWordSplitterSettings
    {
        int MinWordBlockSize { get; }
        int MaxWordBlockSize { get; }
    }
}