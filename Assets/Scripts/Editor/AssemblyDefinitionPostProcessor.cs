using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;

namespace PTP.Editor
{
    public sealed class AssemblyDefinitionPostProcessor : AssetPostprocessor
    {
        private const string AMSDEF_EXTENSION = ".asmdef";
        private const string NAME_FIELD = "name";
        private const string ROOT_NAMESPACE_FIELD = "rootNamespace";

        private void OnPreprocessAsset()
        {
            if (!assetImporter.importSettingsMissing || !IsAsmDefFile(assetPath))
            {
                return;
            }

            if (ProcessAsmdefAsset(assetPath))
            {
                assetImporter.SaveAndReimport();
            }
        }

        private static bool IsAsmDefFile(string filename)
            => !string.IsNullOrWhiteSpace(filename)
               && File.Exists(filename)
               && Path.GetExtension(filename) == AMSDEF_EXTENSION;

        private static bool ProcessAsmdefAsset(string asmdefPath)
        {
            var root = JObject.Parse(File.ReadAllText(asmdefPath));
            if (root.ContainsKey(ROOT_NAMESPACE_FIELD))
            {
                return false;
            }

            root.Add(ROOT_NAMESPACE_FIELD, root.GetValue(NAME_FIELD));
            File.WriteAllText(asmdefPath, root.ToString(Formatting.Indented));
            return true;
        }
    }
}