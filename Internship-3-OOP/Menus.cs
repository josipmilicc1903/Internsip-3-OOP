

namespace ClassHelpers
{
    internal static class Menus
    {
        public static string ReturnInput(string template)
        {
            Console.WriteLine(template);
            Console.Write("Odabir: ");
            string option = Console.ReadLine();
            Console.WriteLine("");
            return option;
        }
        public static string PrintStartMenu()
        {
            string template = """
                START MENU

                1 - Login

                2 - Registration

                """;

            string option = ReturnInput(template);
            return option;
        }
    }
}