namespace PTP.Core
{
    public interface IFilesHandler
    {
        bool Exists(string path);
        void WriteText(string path, string text);
        string ReadText(string path);
    }
}