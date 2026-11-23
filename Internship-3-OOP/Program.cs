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
            Shift shift = new Shift(ShiftName.Day, DateOnly.FromDateTime(DateTime.Today), new List<int> { 1, 2, 4 });
            Console.WriteLine(shift.ShiftDate);
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
