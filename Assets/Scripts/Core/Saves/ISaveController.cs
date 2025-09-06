namespace PTP.Core
{
    public interface ISaveController
    {
        bool HasSaveData(string name);
        bool HasSaveData<TSaveData>(string name) where TSaveData : class, ISaveData, new();
        TSaveData GetSaveData<TSaveData>(string name) where TSaveData : class, ISaveData, new();
        TSaveData CreateSaveData<TSaveData>() where TSaveData : class, ISaveData, new();
        TSaveData CreateSaveData<TSaveData, TCtorData>(TCtorData ctorData) where TSaveData : class, ISaveData, new();
        TSaveData GetOrCreateSaveData<TSaveData>(string name) where TSaveData : class, ISaveData, new();

        TSaveData GetOrCreateSaveData<TSaveData, TCtorData>(string name, TCtorData ctorData)
            where TSaveData : class, ISaveData, new();

        void Load();
        void Save();
    }
}