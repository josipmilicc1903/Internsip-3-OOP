

namespace Internship_3_OOP.ClassHelpers
{
    internal static class Menus
    {
        public static string ReturnInput(string template)
        {
            Console.WriteLine("\n\n\n");
            Console.WriteLine(template);
            Console.Write("Input: ");
            string option = Console.ReadLine();
            Console.WriteLine("");
            return option;
        }
        public static string PrintMainMenu()
        {
            string template = """
                MAIN MENU

                1 - Quests

                2 - Reservations

                3 - Rooms 

                4 - Staff

                5 - Leave Application 

                """;

            string option = ReturnInput(template);
            return option;
        }


        public static string PrintQuestManagmentMenu()
        {
            string template = """
                MAIN MENU

                1 - Registration

                2 - Log in

                3 - Return to previous Menu

                """;

            string option = ReturnInput(template);
            return option;
        }
    }
}