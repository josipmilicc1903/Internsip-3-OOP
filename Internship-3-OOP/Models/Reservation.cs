using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Models
{
    internal class Reservation : Entity
    {
        public int UserId { get; init; }
        public int RoomId { get; init; }

        public DateTime ArriveDate { get; set; }

        public DateTime LeaveDate { get; set; }

        int Price { get; init;  }

        public ReservationStatus reservationStatus { get; set;}

        public Reservation(int userId, int roomId, DateTime arriveDate, DateTime leaveDate, int price, ReservationStatus status)
        {
            UserId = userId;
            RoomId = roomId;
            ArriveDate = arriveDate.AddHours(10);
            LeaveDate = leaveDate.AddHours(10);
            Price = price;
            reservationStatus = status;
        }
    }
}