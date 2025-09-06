using System.Collections.Generic;

namespace PTP.Core
{
    public interface ISourceData
    {
        string Name { get; }
        string Path { get; }
    }

    public interface ISourcesProvider
    {
        IReadOnlyList<ISourceData> Sources { get; }
        int Count { get; }
        ISourceData this[int index] { get; }
        ISourceData this[string sourceName] { get; }
        ISourceData GetSourceByName(string sourceName);
        int GetSourceIndex(string sourceName);
    }
}