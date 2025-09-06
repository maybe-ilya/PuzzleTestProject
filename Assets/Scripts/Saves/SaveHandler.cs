using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PTP.Core;

namespace PTP.Saves
{
    public sealed class SaveHandler : ISaveReader, ISaveWriter
    {
        private readonly IFilesHandler _filesHandler;
        private readonly ISerializer _serializer;
        private readonly ISaveSettings _settings;

        public SaveHandler(
            IFilesHandler filesHandler,
            ISerializer serializer,
            ISaveSettings settings)
        {
            _settings = settings;
            _serializer = serializer;
            _filesHandler = filesHandler;
        }

        public IReadOnlyList<ISaveData> Read()
        {
            var filePath = GetSaveFilePath();
            if (!_filesHandler.Exists(filePath))
            {
                return Array.Empty<ISaveData>();
            }

            return _serializer.TryDeserializeFromFile<ISaveData[]>(filePath, out var result)
                ? result
                : Array.Empty<ISaveData>();
        }

        public void Write(IReadOnlyList<ISaveData> saveData)
        {
            if (saveData == null || saveData.Count == 0)
            {
                return;
            }

            _serializer.SerializeToFile(saveData, GetSaveFilePath());
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private string GetSaveFilePath() => _settings.GetSaveFilePath();
    }
}