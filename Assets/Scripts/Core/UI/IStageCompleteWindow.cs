using System;

namespace PTP.Core
{
    public struct StageCompleteWindowData
    {
        public IStageCompleteData StageCompleteData;
    }

    public interface IStageCompleteWindow : IConfigurableWindow<StageCompleteWindowData>
    {
        event Action StartMenuButtonClick;
        event Action NextStageButtonClick;
    }
}