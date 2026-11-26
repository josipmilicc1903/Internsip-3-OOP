using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Models;
using Internship_3_OOP.Helpers;

namespace Internship_3_OOP.Managments
{
    internal class ReservationManagment
    {
        Hotel _hotel;

        public ReservationManagment(Hotel hotel)
        {
            _hotel = hotel;
        }

        public void RunReservationManagment()
        {
            while (true)
            {
                string input = Pages.ReservationManagmentPage();

                switch (input)
                {
                    case ("1"):
                        _hotel.PrintReservationList(_hotel.Reservations);
                        break;

                    case ("2"):
                        CreateReservation();
                        break;

                    case ("3"):
                        SearchReservationMenu();
                        break;

                    case ("4"):
                        EditReservation();
                        break;

                    case ("5"):
                        break;

                    case ("6"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong input entered");
                        break;
                }
            }
        }


        public void CreateReservation()
        {
            _hotel.PrintUserList(_hotel.Users);

            if (!_hotel.TryChooseUser(out User? user))
                return;

            if (!_hotel.TryGetDate(out DateOnly arriveDate, out DateOnly leaveDate))
                return;

            if (!_hotel.TryChooseRoom(arriveDate, leaveDate, out Room? room))
                return;

            if (!InputHelpers.IsVerified("create", "reservation"))
                return;

            int price = room.NightPrice * (leaveDate.DayNumber - arriveDate.DayNumber);

            _hotel.Reservations.Add(new Reservation(
                user.Id,
                room.Id,
                arriveDate.ToDateTime(TimeOnly.MinValue),
                leaveDate.ToDateTime(TimeOnly.MinValue),
                price,
                Enums.ReservationStatus.Confirmed
            ));

            Console.WriteLine($"\nReservation succesfully made, Price: {price} Euro ");
        }

        public void SearchReservationMenu()
        {
            while (true)
            {
                string input = Pages.SearchReservationMenuPage();

                switch (input)
                {
                    case ("1"):
                        GetReservationById();
                        break;

                    case ("2"):
                        GetReservationsByLastName();
                        break;

                    case ("3"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong input entered");
                        break;

                }
                    
            }

        }

        public void GetReservationById()
        {
            if (!InputHelpers.InputReservationId(out int resId))
                return;

            if (!Validators.DoesReservationIdExists(resId,_hotel.Reservations))
                return;

            _hotel.PrintReservationList(_hotel.Reservations.Where(r => r.Id == resId).ToList());
        }

        public void GetReservationsByLastName()
        {
            Console.Write("Enter last name to find resevrations: ");
            string inputLastName = Console.ReadLine();

            if (!Validators.DoesLastNameExists(inputLastName.Trim(), _hotel.Users, out int userId))
                return;

            var resList = _hotel.Reservations.Where(r => r.UserId == userId).ToList();

            _hotel.PrintReservationList(resList);

        }

        public void EditReservation()
        {
            if (!InputHelpers.InputReservationId(out int resId))
                return;

            if (!Validators.DoesReservationIdExists(resId, _hotel.Reservations))
                return;

            if (!_hotel.TryGetDate(out DateOnly arriveDate, out DateOnly leaveDate)) 
                return;

            int roomId = _hotel.GetRoomIdFromReservationId(resId);
            Reservation reservation = _hotel.GetReservationFromId(resId);
            var roomIdList = _hotel.ReturnAvailableRoomsId(_hotel.Reservations.Where(r => r != reservation).ToList(),arriveDate, leaveDate);

            if (!roomIdList.Contains(roomId))
            {
                Console.WriteLine("\nError, room isn't available on that date");
                return;
            }

            if (!InputHelpers.IsVerified("change", "reservation date"))
                return;

            int price = reservation.Price * Utils.CalculateDays(arriveDate.ToDateTime(new TimeOnly(10, 0)), 
                leaveDate.ToDateTime(new TimeOnly(15,0)));

            reservation.EditReservation(arriveDate, leaveDate, price);
            Console.WriteLine("Reservation succesfully edited");
        }

    }
    
}
