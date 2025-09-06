using PTP.Core;

namespace PTP.Stages
{
    public sealed class StageListLoader : IStageListLoader
    {
        private readonly IFilesHandler _filesHandler;
        private readonly ISerializer _serializer;

        public StageListLoader(
            IFilesHandler filesHandler,
            ISerializer serializer)
        {
            _filesHandler = filesHandler;
            _serializer = serializer;
        }

        public bool IsStageListExist(string sourceName)
            => _filesHandler.Exists(sourceName);

        public StageListData LoadStageList(string sourcePath)
        {
            return _serializer.TryDeserializeFromFile<StageListData>(sourcePath, out var result)
                ? result
                : new StageListData();
        }
    }
}