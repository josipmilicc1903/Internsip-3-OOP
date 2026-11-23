using System.Reflection.Metadata;
using Internship_3_OOP.ClassHelpers;
using Internship_3_OOP.Models;
using Internship_3_OOP.Enums;

namespace Internship_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var hotel = new Hotel(new List<Room>(), new List<Reservation>(), new List<User>(), new List<Employee>(), new List<Shift>());
            var app = new HotelApp();
            app.StartHotelApp();
        }
    }
}
