using System.IO;
using UnityEngine;

namespace PTP.Files
{
    public static class FilesUtils
    {
        public static string ToStrearmingAssetsPath(this string path)
            => Path.Combine(Application.streamingAssetsPath, path);

        public static string ToPersistentDataPath(this string path)
            => Path.Combine(Application.persistentDataPath, path);

        public static string ToUnityDataPath(this string path)
            => Path.Combine(Application.dataPath, path);
    }
}