namespace Internship_3_OOP.Helpers
{
    internal static class Pages
    {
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

            string option = InputHelpers.ReturnInput(template);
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

            string option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string PrintQuestMenu(int userId)
        {
            string template = """
                MAIN MENU

                1 - My Reservations

                2 - New Reservation

                3 - Search Rooms

                4 - Cancell Reservation

                5 - Exit Menu

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }



        

        
    }
}