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

    }
}
