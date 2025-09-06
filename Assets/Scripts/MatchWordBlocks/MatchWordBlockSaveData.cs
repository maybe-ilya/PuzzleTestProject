using System.Collections.Generic;
using PTP.Core;

namespace PTP.MatchWordBlocks
{
    public sealed class MatchWordBlockSaveData : ISaveData
    {
        public struct SourceData
        {
            public string SourceName;
            public int LastCompletedLevelId;
        }

        public const string NAME = "MatchWordBlockSaveData";
        private const int INVALID_LEVEL_ID = -1;

        public string LastPlayedSource;
        public List<SourceData> SourceSaveData = new();

        public string GetName() => NAME;

        public int GetLastCompletedLevelId(string sourceName)
        {
            foreach (var sourceData in SourceSaveData)
            {
                if (!sourceData.SourceName.Equals(sourceName))
                {
                    continue;
                }

                return sourceData.LastCompletedLevelId;
            }

            return INVALID_LEVEL_ID;
        }

        public bool TryGetLastCompletedLevelId(string sourceName, out int lastCompletedLevelId)
        {
            lastCompletedLevelId = INVALID_LEVEL_ID;

            foreach (var sourceData in SourceSaveData)
            {
                if (!sourceData.SourceName.Equals(sourceName))
                {
                    continue;
                }

                lastCompletedLevelId = sourceData.LastCompletedLevelId;
                return true;
            }

            return false;
        }

        public void SetLastCompletedLevelId(string sourceName, int lastCompletedLevelId)
        {
            for (var i = 0; i < SourceSaveData.Count; i++)
            {
                var sourceData = SourceSaveData[i];
                if (!sourceData.SourceName.Equals(sourceName))
                {
                    continue;
                }

                sourceData.LastCompletedLevelId = lastCompletedLevelId;
                SourceSaveData[i] = sourceData;
                return;
            }

            SourceSaveData.Add(new SourceData
            {
                SourceName = sourceName, LastCompletedLevelId = lastCompletedLevelId
            });
        }
    }
}