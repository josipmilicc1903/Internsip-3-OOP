using Internship_3_OOP.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Helpers
{
    internal static class Utils
    {
        public static int CalculateDays(DateTime date1,DateTime date2)
        {
            return (date2.Date - date1.Date).Days;
        }

        public static void PrintAllJobTypes(List<JobType> jobs)
        {
            Console.Write("\n\nJob list: ");
            foreach (var job in jobs)
                Console.Write($"{job}  ");
            Console.WriteLine("\n");
        }

        public static void PrintAllShiftNames(List<ShiftName> shiftNameList)
        {
            Console.Write("\n\nJob list: ");
            foreach (var job in shiftNameList)
                Console.Write($"{job}  ");
            Console.WriteLine("\n");
        }

        public static void PrintAllRoomCategories(List<RoomCategory> roomCategoryList)
        {
            Console.Write("\n\nRoom category list: ");
            foreach (var job in roomCategoryList)
                Console.Write($"{job}  ");
            Console.WriteLine("\n");
        }

    }
}
