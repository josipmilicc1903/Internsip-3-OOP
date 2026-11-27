using System.Reflection.Metadata;
using Internship_3_OOP.Helpers;
using Internship_3_OOP.Models;
using Internship_3_OOP.Enums;

namespace Internship_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Room> rooms = new List<Room>();
            rooms.Add(new Room(101, 1, RoomCategory.Standard, 80, 2));
            rooms.Add(new Room(102, 1, RoomCategory.Standard, 90, 2));
            rooms.Add(new Room(201, 2, RoomCategory.Deluxe, 140, 2));
            rooms.Add(new Room(202, 2, RoomCategory.Deluxe, 160, 4));
            rooms.Add(new Room(301, 3, RoomCategory.Suite, 250, 2));
            rooms.Add(new Room(302, 3, RoomCategory.Suite, 300, 4));


            List<User> users = new List<User>();
            users.Add(new User("Josip", "Milic", new DateOnly(2004, 3, 19), "josipmilic1903@gmail.com", "pajopatak"));
            users.Add(new User("Ivan", "Kovacic", new DateOnly(1998, 7, 12), "ivan.kovacic@gmail.com", "ivan123"));
            users.Add(new User("Andro", "Peric", new DateOnly(2002, 11, 5), "andro.peric@gmail.com", "andro123"));
            users.Add(new User("Marin", "Basic", new DateOnly(1995, 4, 23), "marin.basic@gmail.com", "marin123"));


            List<Staff> staffMembers = new List<Staff>();
            staffMembers.Add(new Staff("Marijan", "Mrkonjic", new DateOnly(2002, 2, 2), GenderType.Male, JobType.Chef));
            staffMembers.Add(new Staff("Petra", "Kovacevic", new DateOnly(1998, 6, 14), GenderType.Female, JobType.HouseKeeper));
            staffMembers.Add(new Staff("Ante", "Peric", new DateOnly(1995, 9, 21), GenderType.Male, JobType.HouseKeeper));
            staffMembers.Add(new Staff("Luka", "Maric", new DateOnly(1999, 3, 17), GenderType.Male, JobType.Receptionist));
            staffMembers.Add(new Staff("Ana", "Basic", new DateOnly(2001, 8, 25), GenderType.Female, JobType.Chef));


            List<Reservation> reservations = new List<Reservation>();

            reservations.Add(new Reservation(7, 1, new DateTime(2026, 12, 1), new DateTime(2026, 12, 5), 320, ReservationStatus.Confirmed));
            reservations.Add(new Reservation(8, 2, new DateTime(2026, 12, 3), new DateTime(2026, 12, 7), 360, ReservationStatus.Confirmed));
            reservations.Add(new Reservation(9, 3, new DateTime(2026, 12, 10), new DateTime(2026, 12, 14), 560, ReservationStatus.Confirmed));
            reservations.Add(new Reservation(10, 4, new DateTime(2026, 12, 5), new DateTime(2026, 12, 8), 480, ReservationStatus.Cancelled));
            reservations.Add(new Reservation(7, 5, new DateTime(2027, 1, 10), new DateTime(2027, 1, 13), 750, ReservationStatus.Confirmed));
            reservations.Add(new Reservation(8, 6, new DateTime(2027, 1, 15), new DateTime(2027, 1, 18), 900, ReservationStatus.Confirmed));
            reservations.Add(new Reservation(9, 1, new DateTime(2026, 10, 5), new DateTime(2026, 10, 9), 320, ReservationStatus.Cancelled));
            reservations.Add(new Reservation(10, 3, new DateTime(2026, 11, 10), new DateTime(2026, 11, 14), 560, ReservationStatus.Confirmed));

            List<Shift> shifts = new List<Shift>();
            shifts.Add(new Shift(ShiftName.Day, new DateOnly(2026, 11, 10), new List<int> { 11, 12, 13, 14 }));

            var hotel = new Hotel(rooms, reservations, users, staffMembers, shifts);
            var app = new HotelApp(hotel);
            app.StartHotelApp();
        }
    }
}
