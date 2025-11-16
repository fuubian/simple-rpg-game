using Simple_RPG_Game.Scenes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game
{
    internal class Game
    {
        private SceneLoader sceneLoader;
        public Game() 
        {
            this.sceneLoader = new SceneLoader();
        }

        public void RunGame()
        {
            string userInput;

            // Game loop
            while (true)
            {
                sceneLoader.LoadCurrentScene();
                userInput = SceneLoader.GetUserInput();
                sceneLoader.UpdateCurrentScene(userInput);
                sceneLoader.SwitchScene();
            }
        }
    }
}
