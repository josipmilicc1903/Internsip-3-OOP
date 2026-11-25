
using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;
using System.Globalization;

namespace Internship_3_OOP.Models
{
    internal class Hotel : Entity
    {
        public List<Room> Rooms { get; set; }
        public List<Reservation> Reservations { get; set; }
        public List<User> Users { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Shift> Shifts { get; set; }

        public Hotel(List<Room> rooms, List<Reservation> reservations, List<User> users, List<Employee> employees, List<Shift> shifts)
        {
            Rooms = rooms;
            Reservations = reservations;
            Users = users;
            Employees = employees;
            Shifts = shifts;
        }

        public int ReturnUserId(string email, string password)
        {
            User? user = Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            int userId = user?.Id ?? 0;
            return userId;
        }


        public List<int> ReturnAvailableRoomsId(DateOnly arriveDate, DateOnly leaveDate)
        {
            var roomList = new List<int>();
            var reservationList = Reservations.Where(r =>
               arriveDate < DateOnly.FromDateTime(r.LeaveDate) &&
               leaveDate > DateOnly.FromDateTime(r.ArriveDate) &&
               r.reservationStatus == ReservationStatus.Confirmed
           ).ToList();

            foreach (var room in Rooms)
            {
                if (reservationList.Any(r => r.RoomId == room.Id))
                {
                    continue;
                }
                roomList.Add(room.Id);
            }
            return roomList;
        }

        public void PrintRoomsByIdList(List<int> roomIdList)
        {
            foreach(var room in Rooms)
            {
                bool doesContain = roomIdList.Contains(room.Id);
                if (doesContain)
                {
                    int count = room.GetReservationCount(Reservations);
                    room.PrintRoom(count);
                }
            }
        }

        public void PrintReservation(Reservation reservation,User user, Room room)
        {
            Console.WriteLine($" Id {reservation.Id} | {user.FirstName} {user.LastName} | Room {room.RoomNumber} ({room.Category}) " +
                $"{DateOnly.FromDateTime(reservation.ArriveDate)} -> {DateOnly.FromDateTime(reservation.LeaveDate)} " +
                $"| {Utils.CalculateDays(reservation.ArriveDate,reservation.LeaveDate)} Nights | {reservation.Price} E | {reservation.reservationStatus}");
        }

        public void PrintReserveationsByUserId(int userId)
        {
            foreach(var reservation in Reservations)
            {
                if (reservation.UserId == userId)
                {
                    var room = Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
                    var user = Users.FirstOrDefault(u => u.Id == userId);
                    if (room != null && user != null)
                    {
                        PrintReservation(reservation,user,room);
                    }
                }
            }
        }

        public void PrintReserveationsByUserId(int userId,ReservationStatus status)
        {
            foreach (var reservation in Reservations)
            {
                if (reservation.UserId == userId && reservation.reservationStatus == status)
                {
                    var room = Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
                    var user = Users.FirstOrDefault(u => u.Id == userId);
                    if (room != null && user != null)
                    {
                        PrintReservation(reservation, user, room);
                    }
                }
            }
        }

        public bool IsValidUserReservation(int userId, int resId, out Reservation? res)
        {
            foreach(var reservation in Reservations)
            {
                if(reservation.UserId == userId && reservation.Id == resId)
                {
                    res = reservation;
                    return true;
                }
            }
            res = null;
            Console.WriteLine("Error, wrong key entered");
            return false;
        }

    }
}
