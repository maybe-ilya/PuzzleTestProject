using System.Collections.Generic;

namespace PTP.Core
{
    public interface ISaveData
    {
        string GetName();
    }

    public interface ISaveReader
    {
        IReadOnlyList<ISaveData> Read();
    }

    public interface ISaveWriter
    {
        void Write(IReadOnlyList<ISaveData> saveData);
    }

    public interface ISaveSettings
    {
        string GetSaveFilePath();
    }
}