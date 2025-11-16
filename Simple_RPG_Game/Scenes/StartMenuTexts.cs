using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Scenes
{
    internal class StartMenuTexts
    {
        public static string menuStartText =
            """
            A Simple RPG Game Made By SirTengo

            (1) Start A New Adventure
            (2) Load An Old Adventure
            (3) Options
            (4) Exit
            """;

        public static string newAdventureText =
            """
            Are you sure you want to start a new adventure?

            (1) Yes
            (2) No
            """;

        public static string oldAventureText =
            """
            Please select which of the adventures you wish to load?

            (1) {save1}
            (2) {save2}
            (3) {save3}
            (4) {save4}
            (5) {save5}

            (0) Return to previous screen
            """;

        public static string optionsText =
            """
            I'm sorry, there are no options available...

            (0) Return to previous screen
            """;

        public static string exitText =
            """
            Good bye!
            """;
    }
}
