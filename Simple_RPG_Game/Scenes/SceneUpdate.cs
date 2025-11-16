using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Scenes
{
    internal class SceneUpdate
    {
        public IScene newScene { get };

        public SceneUpdate(IScene newScene)
        {
            this.newScene = newScene;
        }
    }
}
