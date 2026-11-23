using System.Reflection.Metadata;
using ClassHelpers;
using Models;

namespace Internship_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Josip", "Milic", DateOnly.FromDateTime(DateTime.Now), "josip","josip");
            Console.WriteLine(user.BirthDate);
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
