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
            Hotel hotel = new Hotel(new List<Room>(), new List<Reservation>(), new List<User>(), new List<Employee>(), new List<Shift>());
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
