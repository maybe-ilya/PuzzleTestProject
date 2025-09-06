using PTP.Core;
using PTP.Files;
using PTP.Game;
using PTP.Main.Game;
using PTP.MatchWordBlocks;
using PTP.Saves;
using PTP.Stages;
using PTP.UI;
using PTP.Words;
using UnityEngine;

namespace PTP.Main
{
    internal static class GameEntryPointProvider
    {
        private const string MATCH_WORD_BLOCKS_PATH = "MatchWordBlocksSettings";
        private const string SAVE_CONFIG_PATH = "SaveHandlerSettings";
        private const string SOURCES_CONFIG_PATH = "SourcesSettings";

        internal static IGameEntryPoint GetEntryPoint()
        {
            var gameStateMachine = new GenericStateMachine<IGameState>();
            var gameController = new GameController(gameStateMachine);
            var windowSystem = new WindowSystem();

            var matchWordBlocksSettings = Resources.Load<MatchWordBlocksSettings>(MATCH_WORD_BLOCKS_PATH);
            var wordMatcher = new WordMatcher(matchWordBlocksSettings);
            var wordSplitter = new WordSplitter(matchWordBlocksSettings);

            var filesHandler = new AndroidFilesHandler(new DefaultFilesHandler());
            var jsonSerializer = new JsonSerializer(filesHandler);

            var saveFileHandlerSettings = Resources.Load<SaveHandlerSettings>(SAVE_CONFIG_PATH);
            var saveFileHandler = new SaveHandler(filesHandler, jsonSerializer, saveFileHandlerSettings);
            var saveController = new SaveController(saveFileHandler, saveFileHandler);

            var sourcesConfig = Resources.Load<SourcesSettings>(SOURCES_CONFIG_PATH);
            var stageListLoader = new StageListLoader(filesHandler, jsonSerializer);

            var experience = new MatchWordsBlocksExperience(windowSystem, wordMatcher, wordSplitter);
            var stageDataProvider =
                new MatchWordBlockStageDataProvider(saveController, sourcesConfig, stageListLoader);
            var stageResultProcessor = new MatchWordBlockStageResultProcessor(saveController);

            gameStateMachine.AddState<IInitGameState>(new InitGameState(gameController, saveController));
            gameStateMachine.AddState<IStartGameState>(
                new StartGameState(gameController, windowSystem, saveController));
            gameStateMachine.AddState<IPlayExperienceState>(
                new PlayExperienceState(gameController,
                    experience, stageDataProvider, stageResultProcessor, windowSystem));
            gameStateMachine.AddState<IQuitGameState>(
                new QuitGameState(gameController));

            return gameController;
        }
    }
}