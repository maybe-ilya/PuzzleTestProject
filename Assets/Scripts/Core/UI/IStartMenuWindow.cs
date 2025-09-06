using System;

namespace PTP.Core
{
    public struct StartMenuData
    {
        public int CompletedStagesCount;
    }

    public interface IStartMenuWindow : IConfigurableWindow<StartMenuData>
    {
        event Action PlayButtonClicked;
        event Action QuitButtonClicked;
    }
}