using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Helpers;
using Internship_3_OOP.Models;

namespace Internship_3_OOP.Managments
{
    internal class RoomManagment
    {
        Hotel hotel;

        public RoomManagment(Hotel hotel)
        {
            this.hotel = hotel;
        }

        public void RunRoomManagment()
        {
            while (true)
            {
                string input = Pages.RoomManagmentMenuPage();

                switch (input)
                {
                    case ("1"):
                        break;

                    case ("2"):
                        break;

                    case ("3"):
                        break;

                    case ("4"):
                        break;

                    case ("5"):
                        return;

                    default:
                        Console.WriteLine("\nError, wrong key entered");
                        break;
                }
            }
            
        }
    }
}
