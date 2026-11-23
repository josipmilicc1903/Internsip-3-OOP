

namespace Internship_3_OOP.Helpers.Pages
{
    internal static class Pages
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

        public static List<string> RegistrateUserPage()
        {
            Console.Write("\nEnter User First name: ");
            string firstName = Console.ReadLine();

            Console.Write("\nEnter User Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("\nEnter date of Birth: ");
            string birthDate = Console.ReadLine();

            Console.Write("\nEnter Email: ");
            string email = Console.ReadLine();

            Console.Write("\nEnter Password: ");
            string password = Console.ReadLine();

            Console.Write("\nEnter password again: ");
            string password2 = Console.ReadLine();

            var dataList = new List<string> { firstName, lastName, birthDate, email, password, password2 };
            return dataList;
        }
    }
}