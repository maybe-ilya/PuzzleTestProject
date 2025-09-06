using PTP.Core;
using PTP.Files;
using UnityEngine;

namespace PTP.Saves
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT + nameof(SaveHandlerSettings))]
    public sealed class SaveHandlerSettings : ScriptableObject, ISaveSettings
    {
        [SerializeField]
        private string _saveFilePath = string.Empty;

        public string GetSaveFilePath()
            => _saveFilePath.ToPersistentDataPath();
    }
}