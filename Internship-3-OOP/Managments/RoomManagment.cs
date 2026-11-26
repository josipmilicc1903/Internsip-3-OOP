using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Helpers;
using Internship_3_OOP.Models;

namespace Internship_3_OOP.Managments
{
    internal class RoomManagment
    {
        Hotel _hotel;

        public RoomManagment(Hotel hotel)
        {
            _hotel = hotel;
        }

        public void RunRoomManagment()
        {
            while (true)
            {
                string input = Pages.RoomManagmentMenuPage();

                switch (input)
                {
                    case ("1"):
                        PrintAllRooms();
                        break;

                    case ("2"):
                        AddNewRoom();
                        break;

                    case ("3"):
                        SearchRooms();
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

        public void PrintAllRooms()
        {
            foreach (var room in _hotel.Rooms)
                room.PrintRoom(room.GetReservationCount(_hotel.Reservations));
        }

        public void AddNewRoom()
        {
            var dataList = InputHelpers.AddRoomInput();

            if (!InputHelpers.IsGoodRoomInputAdd(dataList,out var tuple))
                return;

            if (Validators.DoesRoomNumberExistInList(tuple.roomNum, _hotel.Rooms)){
                Console.WriteLine("\nError, you have entered room number that already exists");
                return;
            }

            if (!InputHelpers.IsVerified("add", "room"))
                return;

            Room room = new Room(tuple.roomNum, tuple.floor, tuple.category, tuple.price, tuple.capacity);
            _hotel.Rooms.Add(room);
            Console.WriteLine("\nRoom succesfully added");

        }

        public void SearchRooms()
        {
            while (true)
            {
                string input = Pages.SearchRoomMenu();

                switch (input)
                {
                    case ("1"):
                        _hotel.SearchRoomsByRoomNumber();
                        break;

                    case ("2"):
                        _hotel.SearchRoomsByCategory();
                        break;

                    case ("3"):
                        return;

                    default:
                        Console.WriteLine("\nError, wrong key entered");
                        break;
                }
            }
        }


    }
}
