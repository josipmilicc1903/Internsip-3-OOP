using Internship_3_OOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Internship_3_OOP.Helpers
{
    internal static class Validators
    {
        public static bool IsVerifiedPassword(string password1, string password2)
        {
            bool isTrue = password1 == password2 ? true : false;
            if (isTrue)
            {
                return isTrue;
            }
            Console.WriteLine("\nError, password wasn't verified");
            return false;
        }


        public static bool IsGoodDateInput(string date)
        {
            if (DateOnly.TryParse(date, out DateOnly result))
            {
                return true;
            }
            Console.WriteLine("\nError,Wrong date input");
            return false;


        }

        public static bool IsOverAge(DateOnly birthDate)
        {
            return birthDate <= DateOnly.FromDateTime(DateTime.Today).AddYears(-18);
        }

        public static bool IsValidEmail(string email,List<User> users)
        {
            foreach (var user in users)
            {
                if (email == user.Email)
                {
                    Console.WriteLine("\nErorr, Email you entered already exist");
                    return false;
                }
            }
            return true;
        }
    }
}
