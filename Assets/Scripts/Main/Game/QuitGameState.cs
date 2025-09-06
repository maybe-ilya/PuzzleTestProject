using PTP.Core;
using PTP.Game;
using UnityEngine;

namespace PTP.Main.Game
{
    internal sealed class QuitGameState :
        BaseGameState,
        IQuitGameState
    {
        public QuitGameState(IGameController gameController) : base(gameController)
        {
            Application.wantsToQuit += OnApplicationWantsQuit;
        }

        public void Enter()
        {
            Debug.LogWarning("Quitting Game");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private bool OnApplicationWantsQuit()
        {
            Application.wantsToQuit -= OnApplicationWantsQuit;
            GameController.QuitGame();
            return true;
        }
    }
}