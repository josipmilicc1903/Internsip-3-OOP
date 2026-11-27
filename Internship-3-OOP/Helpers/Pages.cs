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

                1 - Search by Room Number

                2 - Search by Category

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

                4 - Edit reservation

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

                2 - Search by Last name

                3 - Exit to previous menu

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string RoomManagmentMenuPage()
        {
            string template = """
                Room Managment

                1 - List all rooms

                2 - Add new room

                3 - Search room

                4 - Delete room

                5 - Exit

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string DeleteRoomMenu()
        {
            string template = """
                Delete room

                1 - Delete by Room Number

                2 - Delete by Id

                3 - Back 

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string StaffManagmentPage()
        {
            string template = """
                Staff Managment

                1 - List all shifts

                2 - Create new shift

                3 - Add new staff

                4 - Back to main menu

                """;

            string option = InputHelpers.ReturnInput(template);
            return option;
        }


    }
}