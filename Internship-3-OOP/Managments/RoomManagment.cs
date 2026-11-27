using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;
using Internship_3_OOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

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
                        DeleteRooms();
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
            List<RoomCategory> roomCategories = Enum.GetValues<RoomCategory>().ToList();
            var dataList = InputHelpers.AddRoomInput(roomCategories);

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


        public void DeleteRooms()
        {
            while (true)
            {
                string input = Pages.DeleteRoomMenu();

                switch (input)
                {
                    case ("1"):
                        DeleteRoomByRoomNumber();
                        break;

                    case ("2"):
                        DeleteRoomById();
                        break;

                    case ("3"):
                        return;

                    default:
                        Console.WriteLine("\nError, wrong key entered");
                        break;
                }
            }
        }

        public void DeleteRoomByRoomNumber()
        {
            PrintAllRooms();

            if (!InputHelpers.GetRoomNumber(out int roomNum))
                return;

            if (!Validators.DoesRoomNumberExistInList(roomNum, _hotel.Rooms))
            {
                Console.WriteLine("Error, entered non existend number");
                return;
            }

            var room = _hotel.GetRoomFromRoomNumber(roomNum);

            if (Validators.HasRoomReservationStatus(_hotel.Reservations, room.Id, Enums.ReservationStatus.Confirmed))
            {
                Console.WriteLine("\nError, room has confirmed reservation");
                return;
            }
           
            if (!InputHelpers.IsVerified("delete", "room"))
                return;


            _hotel.Reservations.RemoveAll(r => r.RoomId == room.Id);
            _hotel.Rooms.Remove(room);
            Console.WriteLine("\nRoom has been sucesfully deleted");
            
        }

        public void DeleteRoomById()
        {
            PrintAllRooms();

            (bool isTrue,int roomId) = InputHelpers.ChooseRoomIdInput("deleting","room");

            if (!isTrue)
                return;

            if (!Validators.DoesRoomIdEixstsInList(_hotel.Rooms, roomId)){
                Console.WriteLine("\nError, entered wrong room id");
                return;
            }

            var room = _hotel.GetRoomFromId(roomId);

            if (Validators.HasRoomReservationStatus(_hotel.Reservations, room.Id, Enums.ReservationStatus.Confirmed))
            {
                Console.WriteLine("\nError, room has confirmed reservation");
                return;
            }

            if (!InputHelpers.IsVerified("delte", "room"))
                return;

            _hotel.Reservations.RemoveAll(r => r.RoomId == room.Id);
            _hotel.Rooms.Remove(room);
            Console.WriteLine("\nRoom is succesfully deleted");

        }


    }
}
