using ClassHelpers;

internal class HotelApp
{
    //class login
    //class registration
    //class hotel
    //class manageShifts
    //class manageReservation
    //class manageRoom
    //static class Menus (not in hotelApp)

    public void StartHotelApp()
    {
        while (true)
        {
            string input = Menus.PrintStartMenu();
            switch (input)
            {
                case ("1"):
                    break;

                case ("2"):
                    break;

                case ("0"):
                    return;

                default:
                    Console.WriteLine("Erorr, wrong input entered\n\n\n");
                    break;
            }
        }
    }
}
