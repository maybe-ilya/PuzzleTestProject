using System;

namespace PTP.Core
{
    public sealed class StageData
    {
        public string[] TargetWords = Array.Empty<string>();
    }

    public sealed class StageListData
    {
        public StageData[] Stages = Array.Empty<StageData>();

        public int Count => Stages.Length;
    }

    public enum StageState
    {
        None = 0,
        InProgress = 1,
        Succeeded = 2,
        Failed = 3,
    }

    public interface IStageCompleteData
    {
        string Source { get; }
        int StageId { get; }
        StageState State { get; }
        string GetMessage();
    }

    public struct StageLaunchData
    {
        public string Source;
        public int Id;
        public StageData Stage;
    }
}