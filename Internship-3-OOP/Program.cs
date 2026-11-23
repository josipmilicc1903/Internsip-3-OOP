using System.Reflection.Metadata;
using ClassHelpers;
using Models;
using Enums;

namespace Internship_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Reservation res = new Reservation(1, 2, DateTime.Today, DateTime.Today.AddDays(2),200,ReservationStatus.Confirmed);
            Console.WriteLine(res.reservationStatus);
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
