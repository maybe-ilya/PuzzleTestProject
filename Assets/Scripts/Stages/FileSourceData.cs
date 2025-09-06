using System;
using PTP.Core;
using PTP.Files;
using UnityEngine;

namespace PTP.Stages
{
    [Serializable]
    public sealed class FileSourceData : ISourceData
    {
        public enum FilePathType
        {
            Absolute = 0,
            Data = 1,
            PersistentData = 2,
            StreamingAssets = 3
        }

        [SerializeField]
        private string _path;

        [SerializeField]
        private FilePathType _type;

        public string Name => _path;

        public string Path
            => GetFilePath(_type, _path);

        private static string GetFilePath(FilePathType type, string path)
        {
            switch (type)
            {
                case FilePathType.Data:
                    return path.ToUnityDataPath();
                case FilePathType.PersistentData:
                    return path.ToPersistentDataPath();
                case FilePathType.StreamingAssets:
                    return path.ToStrearmingAssetsPath();
                case FilePathType.Absolute:
                default:
                    return path;
            }
        }
    }
}