using PTP.Core;

namespace PTP.MatchWordBlocks
{
    public sealed class MatchWordBlockStageResultProcessor : IExperienceStageResultProcessor
    {
        private readonly ISaveController _saveController;

        public MatchWordBlockStageResultProcessor(ISaveController saveController)
        {
            _saveController = saveController;
        }

        public void Process(IStageCompleteData stageCompleteData)
        {
            var mainSaveData = _saveController.GetOrCreateSaveData<MainSaveData>(MainSaveData.NAME);
            mainSaveData.CompletedStages++;

            var matchWordBlockSaveData =
                _saveController.GetOrCreateSaveData<MatchWordBlockSaveData>(MatchWordBlockSaveData.NAME);
            matchWordBlockSaveData.LastPlayedSource = stageCompleteData.Source;
            matchWordBlockSaveData.SetLastCompletedLevelId(stageCompleteData.Source, stageCompleteData.StageId);

            _saveController.Save();
        }
    }
}