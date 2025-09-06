namespace PTP.Core
{
    public sealed class MainSaveData : ISaveData
    {
        public const string NAME = "MainSaveData";

        public int CompletedStages;

        public string GetName() => NAME;
    }
}