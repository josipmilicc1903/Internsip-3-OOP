using System;
using System.Collections.Generic;
using System.Text;

namespace Internship_3_OOP.Helpers
{
    internal static class InputHelpers
    {

       public static bool IsVerified(string var1, string var2)
        {
            Console.Write($"\nAre you sure you want to {var1} {var1} (y/n): ");
            string input=Console.ReadLine();

            if(input == "y")
            {
                return true;
            }
            Console.WriteLine($"\n{var1} {var2} cancelled");
            return false;


        }


        public static string ReturnInput(string template)
        {
            Console.WriteLine("\n\n\n");
            Console.WriteLine(template);
            Console.Write("Input: ");
            string option = Console.ReadLine();
            Console.WriteLine("");
            return option;
        }

        public static (string email, string password) LogInInput()
        {
            Console.Write("\n\nEnter Email or Q for exit: ");
            string email = Console.ReadLine();

            Console.Write("\nEnter Password or Q for exit: ");
            string password = Console.ReadLine();

            return (email, password);
        }


        public static List<string> RegistrateUserPage()
        {
            Console.Write("\nEnter User First name: ");
            string firstName = Console.ReadLine();

            Console.Write("\nEnter User Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("\nEnter date of Birth: ");
            string birthDate = Console.ReadLine();

            Console.Write("\nEnter Email: ");
            string email = Console.ReadLine();

            Console.Write("\nEnter Password: ");
            string password = Console.ReadLine();

            Console.Write("\nEnter password again: ");
            string password2 = Console.ReadLine();

            var dataList = new List<string> { firstName.Trim(), lastName.Trim(), birthDate, email.Trim(), password, password2 };
            return dataList;
        }

        public static (string arriveDate, string leaveDate) InputDates()
        {
            Console.Write("\nInput arrive date: ");
            string arriveDate = Console.ReadLine();

            Console.Write("\nInput leave date: ");
            string leaveDate = Console.ReadLine();

            return (arriveDate, leaveDate);

        }

        public static (bool isTrue,int roomId) ChooseRoomIdInput()
        {
            Console.Write("\nChoose room by Id or Q to quit: ");
            string input = Console.ReadLine();
            if(int.TryParse(input,out int result)){
                return (true, result);
            }
            else
            {
                if(input.ToLower() == "q")
                {
                    Console.WriteLine("\nCreating reservation stopped");
                    return (false,0);
                }
                Console.WriteLine("\nError, you have to enter number");
                
            }
            return (false, 0);
        }





    }
}
