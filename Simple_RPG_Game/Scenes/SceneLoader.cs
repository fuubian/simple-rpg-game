using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Scenes
{
    internal class SceneLoader
    {
        private IScene currentScene;
        public SceneLoader() 
        {
            currentScene = new StartMenu();
        }

        /*
         * Switch the scene, if the SceneUpdate object in currentScene was updated
         */
        public void SwitchScene()
        {
            SceneUpdate sceneUpdate = currentScene.nextScene;
            if (sceneUpdate.newScene != null && sceneUpdate != currentScene)
            {
                currentScene = sceneUpdate.newScene;
            }
        }

        public void LoadCurrentScene()
        {
            currentScene.LoadScene();
        }

        public void UpdateCurrentScene(string userInput)
        {
            currentScene.HandleInput(userInput);
        }

        public static string GetUserInput()
        {
            Console.Write("\nYour input: ");
            string userInput = Console.ReadLine();

            if (userInput != null)
                return userInput;

            return "-1";
        }
    }
}
