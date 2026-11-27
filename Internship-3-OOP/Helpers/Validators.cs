using Internship_3_OOP.Enums;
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


        public static bool IsGoodDateInput(string strDate,out DateOnly date)
        {
            if (DateOnly.TryParse(strDate, out date))
            {
                return true;
            }
            Console.WriteLine("\nError,Wrong date input");
            return false;


        }

        public static bool IsOverCertainAge(DateOnly birthDate,int parameter)
        {
            return birthDate <= DateOnly.FromDateTime(DateTime.Today).AddYears(-parameter);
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

        public static bool IsValidReservationDate(DateOnly arriveDate, DateOnly leaveDate)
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

        public static bool DoesUserHaveReservation(int userId,List<Reservation> reservations)
        {
            foreach(var reservation in reservations)
            {
                if (reservation.UserId == userId)
                    return true;
            }
            Console.WriteLine("\nUser does not have reservation");
            return false;
        }

        public static bool IsReservationChangable(Reservation reservation,string action)
        {
            if(reservation.ArriveDate > DateTime.Now.AddHours(48))
            {
                return true;
            }
            Console.WriteLine($"\nCan't {action} reservation inside 48 hours or in past");
            return false;
        }

        public static bool HasSpecificReservationStatus(int userId, ReservationStatus status,List<Reservation> reservations)
        {
            foreach (var reservation in reservations)
            {
                if (reservation.reservationStatus == status)
                    return true;
            }
            Console.WriteLine($"User dos not have {status} reservation");
            return false;
        }

        public static bool DoesReservationIdExists(int resId,List<Reservation> reservations)
        {
            if (reservations.FirstOrDefault(r => r.Id == resId) != null)
                return true;

            Console.WriteLine("Error, Reservation Id does not exist");
            return false;
        }

        public static bool DoesLastNameExists(string lastName,List<User> users,out int userId)
        {
            foreach (var user in users)
            {
                if (user.LastName == lastName)
                {
                    userId = user.Id;
                    return true;

                }
            }
            userId = 0;
            Console.WriteLine("\nError, Last name does not exist");
            return false;
        }

        public static bool DoesRoomNumberExistInList(int roomNumber,List<Room> rooms)
        {
            var filtrate = rooms.Where(r => r.RoomNumber == roomNumber).ToList();
            return filtrate.Count > 0;
        }

        public static bool HasRoomReservationStatus(List<Reservation> reservations,int roomId,ReservationStatus status)
        {
            foreach(var reservation in reservations)
            {
                if (reservation.RoomId == roomId && reservation.reservationStatus == status)
                    return true;
            }
            return false;
        }

        public static bool DoesRoomIdEixstsInList(List<Room> rooms, int roomId)
        {
           return rooms.Any(r => r.Id == roomId);
        }

        public static bool HasUserShift(List<Shift> shifts,DateOnly date,List <int> staffIds)
        {
            var list = shifts.Where(s => s.ShiftDate == date).ToList();
            foreach( var shift in list)
            {
                if (shift.StaffMembersId.Any(x => staffIds.Contains(x)))
                    return true;
            }
            return false;
        }

    }
}
