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
            Employee employee = new Employee("josip", "milic", DateOnly.FromDateTime(DateTime.Today), GenderType.Male, "sobar");
            Console.WriteLine(employee.JobType);
            //var app = new HotelApp();
            //app.StartHotelApp();
        }
    }
}
