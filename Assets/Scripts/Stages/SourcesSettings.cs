using System;
using System.Collections.Generic;
using PTP.Core;
using UnityEngine;

namespace PTP.Stages
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT + nameof(SourcesSettings))]
    public sealed class SourcesSettings : ScriptableObject, ISourcesProvider
    {
        [SerializeField]
        private FileSourceData[] _sourcesPathDatas = Array.Empty<FileSourceData>();

        private Dictionary<string, ISourceData> _sourcesByNames;

        public IReadOnlyList<ISourceData> Sources => _sourcesPathDatas;

        public int Count => _sourcesPathDatas.Length;

        public ISourceData this[int index]
            => _sourcesPathDatas[index];

        public ISourceData this[string sourceName]
            => GetSourceByName(sourceName);

        public ISourceData GetSourceByName(string sourceName)
        {
            InitSourcesByNamesIfNeeded();
            return _sourcesByNames.GetValueOrDefault(sourceName);
        }

        public int GetSourceIndex(string sourceName)
            => Array.FindIndex(_sourcesPathDatas, data => data.Name.Equals(sourceName));

        private void InitSourcesByNamesIfNeeded()
        {
            if (_sourcesByNames is not null)
            {
                return;
            }

            _sourcesByNames = new Dictionary<string, ISourceData>();
            foreach (var pathData in _sourcesPathDatas)
            {
                _sourcesByNames.Add(pathData.Name, pathData);
            }
        }
    }
}