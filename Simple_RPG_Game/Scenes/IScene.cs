using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Scenes
{
    internal interface IScene
    {
        public SceneUpdate nextScene { get; }
        void LoadScene();
        bool HandleInput(string userInput);
    }
}
