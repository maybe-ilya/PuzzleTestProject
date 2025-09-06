using System;
using PTP.Core;
using UnityEngine;

namespace PTP.MatchWordBlocks
{
    public sealed class MatchWordBlockStageDataProvider : IExperienceStageDataProvider
    {
        private readonly ISaveController _saveController;
        private readonly ISourcesProvider _sourcesProvider;
        private readonly IStageListLoader _stageListLoader;

        private bool _allSourcesInvalid = false;

        public MatchWordBlockStageDataProvider(
            ISaveController saveController,
            ISourcesProvider sourcesProvider,
            IStageListLoader stageListLoader)
        {
            _saveController = saveController;
            _sourcesProvider = sourcesProvider;
            _stageListLoader = stageListLoader;
        }

        public StageLaunchData GetNextStageData()
        {
            if (_allSourcesInvalid)
            {
                Debug.LogError("All sources are invalid. Returning dummy stage data.");
                return GetDummyStageData();
            }

            var sourcesCount = _sourcesProvider.Count;
            if (sourcesCount == 0)
            {
                Debug.LogError("No sources are available. Returning dummy stage data.");
                return GetDummyStageData();
            }

            var saveData = GetSaveData();
            var lastPlayedSource = saveData.LastPlayedSource;
            var lastPlayedSourceIndex = Math.Max(0, _sourcesProvider.GetSourceIndex(lastPlayedSource));
            
            for (int iteration = 0, checkIndex = lastPlayedSourceIndex;
                 iteration < sourcesCount;
                 iteration++, checkIndex = IncreaseIndex(checkIndex, sourcesCount))
            {
                var sourceToPlay = _sourcesProvider[checkIndex];

                if (!_stageListLoader.IsStageListExist(sourceToPlay.Path))
                {
                    Debug.LogWarning($"Source {sourceToPlay.Name} does not exist. Skipping.");
                    continue;
                }

                var sourceStageList = _stageListLoader.LoadStageList(sourceToPlay.Path);
                if (sourceStageList.Count == 0)
                {
                    Debug.LogWarning($"Source {sourceToPlay.Name} has empty stage list. Skipping.");
                    continue;
                }

                var stageToPlayIndex = saveData.GetLastCompletedLevelId(sourceToPlay.Name);

                if (sourcesCount > 1
                    && checkIndex == lastPlayedSourceIndex
                    && stageToPlayIndex == sourceStageList.Stages.Length - 1)
                {
                    Debug.LogWarning($"Player reached end of stage list of source {sourceToPlay.Name}. Skipping.");
                    continue;
                }

                stageToPlayIndex = IncreaseIndex(stageToPlayIndex, sourceStageList.Stages.Length);

                return new StageLaunchData
                {
                    Source = sourceToPlay.Name,
                    Id = stageToPlayIndex,
                    Stage = sourceStageList.Stages[stageToPlayIndex]
                };
            }

            _allSourcesInvalid = true;
            Debug.LogError("All sources are invalid. Returning dummy stage data.");
            return GetDummyStageData();

            int IncreaseIndex(int index, int limit) => (index + 1) % limit;
        }

        private MatchWordBlockSaveData GetSaveData()
            => _saveController.GetOrCreateSaveData<MatchWordBlockSaveData>(MatchWordBlockSaveData.NAME);

        private StageLaunchData GetDummyStageData()
        {
            return new StageLaunchData
            {
                Source = "Dummy",
                Id = 0,
                Stage = new StageData
                {
                    TargetWords = new[] { "koleso", "doroga", "kianka", "babula" }
                }
            };
        }
    }
}