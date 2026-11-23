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

        
       

    }
}
