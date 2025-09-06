using System.Text;
using PTP.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace PTP.Files
{
    public sealed class AndroidFilesHandler : IFilesHandler
    {
        private const string JAR_FILE_MARK = "jar";

        private readonly IFilesHandler _defaultHandler;

        public AndroidFilesHandler(IFilesHandler defaultHandler)
        {
            _defaultHandler = defaultHandler;
        }

        public bool Exists(string path)
        {
            if (!IsJARFilePath(path))
            {
                return _defaultHandler.Exists(path);
            }

            using var request = UnityWebRequest.Get(path);
            Debug.LogWarning($"Sending request to {path}");
            request.SendWebRequest();

            while (!request.isDone)
            {
                // Keep waiting
            }

            if (!IsWebRequestSuccessful(request))
            {
                Debug.LogError(request.error);
                return false;
            }

            return true;
        }

        public void WriteText(string path, string text)
        {
            _defaultHandler.WriteText(path, text);
        }

        public string ReadText(string path)
        {
            if (!IsJARFilePath(path))
            {
                return _defaultHandler.ReadText(path);
            }

            using var request = UnityWebRequest.Get(path);
            Debug.LogWarning($"Sending request to {path}");
            request.SendWebRequest();

            while (!request.isDone)
            {
                // Keep waiting
            }

            if (!IsWebRequestSuccessful(request))
            {
                Debug.LogError(request.error);
                return string.Empty;
            }

            return Encoding.UTF8.GetString(request.downloadHandler.data);
        }

        private static bool IsJARFilePath(string path)
            => Application.platform == RuntimePlatform.Android && path.StartsWith(JAR_FILE_MARK);

        private bool IsWebRequestSuccessful(UnityWebRequest request)
            => string.IsNullOrWhiteSpace(request.error)
               && request.result == UnityWebRequest.Result.Success;
    }
}