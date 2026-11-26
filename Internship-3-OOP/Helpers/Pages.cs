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


        public static string PrintQuestLoginMenu()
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

        public static string PrintQuestManagmentMenu()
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

        public static string SearchRoomMenu()
        {
            string template = """
                Search room

                1 - By Room Number

                2 - By Category

                3 - Back 

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string ReservationManagmentPage()
        {
            string template = """
                Search room

                1 - List all reservations

                2 - Create Reservation

                3 - Search reservation

                4 - Edit reservaion

                5 - delete reservation

                6 - Back 

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;

        }

        public static string SearchReservationMenuPage()
        {
            string template = """
                        Search Reservation

                        1 - Search by Id

                        2 - Search by QuestLastName

                        3 - Exit to previous Menu
                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }




    }
}