using System;
using System.Collections.Generic;
using System.Linq;
using PTP.Core;

namespace PTP.Saves
{
    public sealed class SaveController : ISaveController
    {
        private readonly ISaveReader _saveReader;
        private readonly ISaveWriter _saveWriter;

        private readonly Dictionary<string, ISaveData> _saveData;

        public SaveController(ISaveReader saveReader,
            ISaveWriter saveWriter)
        {
            _saveReader = saveReader;
            _saveWriter = saveWriter;

            _saveData = new Dictionary<string, ISaveData>();
        }

        public bool HasSaveData(string name)
            => _saveData.ContainsKey(name);

        public bool HasSaveData<TSaveData>(string name)
            where TSaveData : class, ISaveData, new()
            => _saveData.TryGetValue(name, out var foundData) && foundData is TSaveData;

        public TSaveData GetSaveData<TSaveData>(string name)
            where TSaveData : class, ISaveData, new()
        {
            if (!_saveData.TryGetValue(name, out var foundData))
            {
                return null;
            }

            return foundData as TSaveData;
        }

        public TSaveData CreateSaveData<TSaveData>()
            where TSaveData : class, ISaveData, new()
        {
            var saveData = (TSaveData)Activator.CreateInstance(typeof(TSaveData));
            _saveData.Add(saveData.GetName(), saveData);
            return saveData;
        }

        public TSaveData CreateSaveData<TSaveData, TCtorData>(TCtorData ctorData)
            where TSaveData : class, ISaveData, new()
        {
            var saveData = (TSaveData)Activator.CreateInstance(typeof(TSaveData), ctorData);
            _saveData.Add(saveData.GetName(), saveData);
            return saveData;
        }

        public TSaveData GetOrCreateSaveData<TSaveData>(string name)
            where TSaveData : class, ISaveData, new()
            => GetSaveData<TSaveData>(name) ?? CreateSaveData<TSaveData>();

        public TSaveData GetOrCreateSaveData<TSaveData, TCtorData>(string name, TCtorData ctorData)
            where TSaveData : class, ISaveData, new()
            => GetSaveData<TSaveData>(name) ?? CreateSaveData<TSaveData, TCtorData>(ctorData);

        public void Load()
        {
            var data = _saveReader.Read();

            if (data.Count == 0)
            {
                return;
            }

            foreach (var saveData in data)
            {
                _saveData.Add(saveData.GetName(), saveData);
            }
        }

        public void Save()
        {
            _saveWriter.Write(_saveData.Values.ToArray());
        }
    }
}