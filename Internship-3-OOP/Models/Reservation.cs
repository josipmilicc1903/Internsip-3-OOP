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

        public int Price { get; init;  }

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
            Console.WriteLine($" Id {this.Id} | {user.FirstName} {user.LastName} | Room {room.RoomNumber} ({room.Category}) " +
                $"{DateOnly.FromDateTime(this.ArriveDate)} -> {DateOnly.FromDateTime(this.LeaveDate)} " +
                $"| {Utils.CalculateDays(this.ArriveDate, this.LeaveDate)} Nights | {this.Price} E | {this.reservationStatus}");
        }


    }
}