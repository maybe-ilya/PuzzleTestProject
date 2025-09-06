using System;
using System.IO;
using PTP.Core;
using UnityEngine;

namespace PTP.Files
{
    public sealed class DefaultFilesHandler : IFilesHandler
    {
        public bool Exists(string path)
            => File.Exists(path);

        public void WriteText(string path, string text)
        {
            CreateDirectoryIfNeeded(path);
            File.WriteAllText(path, text);
        }

        public string ReadText(string path)
            => File.ReadAllText(path);

        private void CreateDirectoryIfNeeded(string path)
        {
            var directory = Path.GetDirectoryName(path);

            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException($"Cannot create directory with empty path for file {path}");
            }

            if (!Directory.Exists(directory))
            {
                Debug.Log($"Creating directory {directory} for file {path}");
                Directory.CreateDirectory(directory);
            }
        }
    }
}