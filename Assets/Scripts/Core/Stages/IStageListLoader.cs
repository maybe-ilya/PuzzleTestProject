namespace PTP.Core
{
    public interface IStageListLoader
    {
        bool IsStageListExist(string sourceName);
        StageListData LoadStageList(string sourcePath);
    }
}