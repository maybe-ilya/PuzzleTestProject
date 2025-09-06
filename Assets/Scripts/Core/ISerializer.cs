namespace PTP.Core
{
    public interface ISerializer
    {
        void SerializeToFile<T>(T value, string filePath);
        T DeserializeFromFile<T>(string filePath);
        bool TryDeserializeFromFile<T>(string filePath, out T result);
    }
}