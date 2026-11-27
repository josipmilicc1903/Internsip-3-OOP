using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Models;
using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;

namespace Internship_3_OOP.Managments
{
    internal class StaffManagment
    {
        Hotel _hotel;

        public StaffManagment(Hotel hotel)
        {
            _hotel = hotel;
        }

        public void RunStaffManagment()
        {
            while (true)
            {
                string input = Pages.StaffManagmentPage();

                switch (input)
                {
                    case ("1"):
                        break;

                    case ("2"):
                        break;

                    case ("3"):
                        break;

                    case ("4"):
                        return;

                    default:
                        Console.WriteLine("\nError, wrong key input");
                        break;
                }
            }
        }

        public void CreateNewStaffMember()
        {


        }


    }
}
