using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Scenes
{
    internal enum StartMenuState
    {
        StartScreen, StartNewAdventure, LoadOldAdventure, Options, ExitGame
    }

    internal class StartMenu : IScene
    {
        public SceneUpdate nextScene { get; }
        private StartMenuState sceneState = StartMenuState.StartScreen;
        private Dictionary<StartMenuState, string> StateTextDict = new Dictionary<StartMenuState, string>
        {
            { StartMenuState.StartScreen, StartMenuTexts.menuStartText }
        };

        public void LoadScene()
        {
            Console.WriteLine(StateTextDict[sceneState]);

            if (sceneState == StartMenuState.ExitGame)
            {
                Environment.Exit(0);
            }
        }

        public bool HandleInput(string userInput)
        {
            try
            {
                int userInputInteger = Int32.Parse(userInput);
                switch (sceneState)
                {
                    case StartMenuState.StartScreen:
                        return HandleInputStartScreen(userInputInteger);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        private bool HandleInputStartScreen(int userInput)
        {
            if (userInput < 1 || userInput > 4)
                return false;

            sceneState = userInput switch
            {
                1 => StartMenuState.StartNewAdventure,
                2 => StartMenuState.LoadOldAdventure,
                3 => StartMenuState.Options,
                4 => StartMenuState.ExitGame,
                _ => default
            };
            return true;
        }
    }
}
