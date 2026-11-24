
using Internship_3_OOP.Enums;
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


        public int ReturnId(string email, string password)
        {
            User? user = Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            int userId = user?.Id ?? 0;
            return userId;
        }


        public List<int> ReturnAvailableRoomsId(DateOnly arriveDate, DateOnly leaveDate)
        {
            var roomList = new List<int>();
            var reservationList= Reservations.Where(r =>
                ((DateOnly.FromDateTime(r.ArriveDate) >= arriveDate && DateOnly.FromDateTime(r.ArriveDate) < leaveDate) ||
                (DateOnly.FromDateTime(r.LeaveDate) > arriveDate && DateOnly.FromDateTime(r.LeaveDate) <= leaveDate)) &&
                r.reservationStatus ==  ReservationStatus.Confirmed
            ).ToList();

            Console.WriteLine("\n");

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
                    int count = room.ReservationCount(Reservations);
                    room.PrintRoom(count);
                }
            }
        }
        

    }
}
