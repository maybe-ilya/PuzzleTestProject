using UnityEngine;

namespace PTP.Main
{
    internal static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            var entryPoint = GameEntryPointProvider.GetEntryPoint();
            entryPoint.Launch();
        }
    }
}