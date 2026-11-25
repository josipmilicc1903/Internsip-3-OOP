using Internship_3_OOP.Helpers;
using Internship_3_OOP.Managments;
using Internship_3_OOP.Models;

internal class HotelApp
{
    Hotel _hotel;
    QuestManagment _questManagment;
    ReservationManagment _reservationManagment;
    //class manageReservation
    //class manageRoom
    //class favorites
    //static class Menus (not in hotelApp)

    public HotelApp(Hotel hotel)
    {
        _hotel = hotel;
        _questManagment = new QuestManagment(_hotel);
        _reservationManagment = new ReservationManagment(_hotel);
    }

    public void StartHotelApp()
    {
        while (true)
        {
            string input = Pages.PrintMainMenu();
            switch (input)
            {
                case ("1"):
                    _questManagment.RunQuestmanagment();
                    break;

                case ("2"):
                    _reservationManagment.RunReservationManagment();
                    break;

                case ("3"):
                    break;

                case ("4"):
                    break;

                case ("5"):
                    return;

                default:
                    Console.WriteLine("Error, wrong input entered");
                    break;
            }
        }
    }
}
