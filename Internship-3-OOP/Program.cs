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
            Room room = new Room(101,1,RoomCategory.Deluxe, 200,4);
            Console.WriteLine(room.RoomNumber);
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
