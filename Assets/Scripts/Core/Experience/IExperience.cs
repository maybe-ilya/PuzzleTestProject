using System;

namespace PTP.Core
{
    public interface IExperience
    {
        StageState StageState { get; }
        void Launch(StageLaunchData stageLaunchData);
        void Dismiss();
        event Action<IStageCompleteData> OnStageComplete;
    }
}