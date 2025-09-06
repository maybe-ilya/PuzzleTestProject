using PTP.Core;
using Unity.Serialization.Json;
using UnityEngine;

namespace PTP.Files
{
    public sealed class JsonSerializer : ISerializer
    {
        private readonly IFilesHandler _filesHandler;

        public JsonSerializer(IFilesHandler filesHandler)
        {
            _filesHandler = filesHandler;
        }

        public void SerializeToFile<T>(T value, string filePath)
        {
            var json = JsonSerialization.ToJson(value);

            Debug.Log($"Serializing object of {typeof(T).Name} to {filePath} = > {json}");

            _filesHandler.WriteText(filePath, json);
        }

        public T DeserializeFromFile<T>(string filePath)
        {
            var json = _filesHandler.ReadText(filePath);

            Debug.Log($"Deserializing json of {typeof(T).Name} form path {filePath} = {json}");

            return JsonSerialization.FromJson<T>(json);
        }

        public bool TryDeserializeFromFile<T>(string filePath, out T result)
        {
            var json = _filesHandler.ReadText(filePath);

            Debug.Log($"Deserializing json of {typeof(T).Name} form path {filePath} = {json}");

            if (JsonSerialization.TryFromJson(json, out result, out var deserializationResult))
            {
                return true;
            }

            foreach (var log in deserializationResult.Logs)
            {
                Debug.Log(log.ToString());
            }

            foreach (var warning in deserializationResult.Warnings)
            {
                Debug.LogWarning(warning.ToString());
            }

            foreach (var error in deserializationResult.Errors)
            {
                Debug.LogError(error.ToString());
            }

            result = default;
            return false;
        }
    }
}