using Internship_3_OOP.Models;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Internship_3_OOP.Helpers
{
    internal static class Validators
    {
        public static bool IsVerifiedPassword(string password1, string password2)
        {
            bool isTrue = password1 == password2 ? true : false;
            if (!isTrue)
            {
                Console.WriteLine("\nError, password wasn't verified");
                return false;
            }

            if (password1.Length < 6)
            {
                Console.WriteLine("\nError, Password must be longer than 5 characters");
                return false;
            }

            if (password1.Contains(' '))
            {
                Console.WriteLine("\nError, password can't contain whitespace");
                return false;
            }
            return true;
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

        public static bool IsverifiedLogin(string email,string password,List<User> users)
        {
            foreach(var user in users)
            {
                if(user.Email == email && user.Password == password)
                {
                    return true;
                }
            }
            Console.WriteLine("\nWrong Email address or Password");
            return false;
        }

        public static bool IsEmptyInput(List <string> dataList)
        {
            foreach(var data in dataList)
            {
                if (data.Length == 0)
                {
                    Console.WriteLine("\nErorr, inputs can't be empty");
                    return true;
                }
            }

            return false;
        }

        public static bool IsPastDate(DateOnly date)
        {
            if ( date < DateOnly.FromDateTime(DateTime.Today))
            {
                return true;
            }
            return false;
        }

        public static bool IsValidReservationdate(DateOnly arriveDate, DateOnly leaveDate)
        {
            if(IsPastDate(arriveDate) || IsPastDate(leaveDate))
            {
                Console.WriteLine("Error, arrive date and leave date can't be in past");
                return false;
            }
            
            if( arriveDate >= leaveDate)
            {
                Console.WriteLine("Error, leave date can't be smaller or equal to arrive date");
                return false;
            }

            return true;
        }

        

    }
}
