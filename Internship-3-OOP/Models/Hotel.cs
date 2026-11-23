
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
    }
}
