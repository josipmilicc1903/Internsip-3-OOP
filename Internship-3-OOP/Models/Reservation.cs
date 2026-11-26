using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;

namespace Internship_3_OOP.Models
{
    internal class Reservation : Entity
    {
        public int UserId { get; init; }
        public int RoomId { get; init; }

        public DateTime ArriveDate { get; set; }

        public DateTime LeaveDate { get; set; }

        public int Price { get; private set;  }

        public ReservationStatus reservationStatus { get; set;}

        public Reservation(int userId, int roomId, DateTime arriveDate, DateTime leaveDate, int price, ReservationStatus status)
        {
            UserId = userId;
            RoomId = roomId;
            ArriveDate = arriveDate.AddHours(15);
            LeaveDate = leaveDate.AddHours(10);
            Price = price;
            reservationStatus = status;
        }

        public void PrintReservation(User user, Room room)
        {
            Console.WriteLine($"Id {this.Id} | {user.FirstName} {user.LastName} | Room {room.RoomNumber} ({room.Category}) " +
                $"{DateOnly.FromDateTime(this.ArriveDate)} -> {DateOnly.FromDateTime(this.LeaveDate)} " +
                $"| {Utils.CalculateDays(this.ArriveDate, this.LeaveDate)} Nights | {this.Price} E | {this.reservationStatus}");
        }

        public void EditReservation(DateOnly arriveDate,DateOnly leaveDate, int nightPrice)
        {
            ArriveDate = arriveDate.ToDateTime(new TimeOnly(10, 0));
            LeaveDate = leaveDate.ToDateTime(new TimeOnly(15, 0));
            Price = Utils.CalculateDays(LeaveDate, ArriveDate) * nightPrice;
            LastChanges = DateTime.Now;
        }


    }
}