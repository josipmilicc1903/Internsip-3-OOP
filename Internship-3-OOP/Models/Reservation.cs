using Enums;

namespace Models
{
    internal class Reservation : Entity
    {
        public int UserId { get; init; }
        public int RoomId { get; init; }

        public DateTime ArriveDate { get; set; }

        public DateTime LeaveDate { get; set; }

        int Price { get; set;  }

        public ReservationStatus reservationStatus { get; set;}

        public Reservation(int userId, int roomId, DateTime arriveDate, DateTime leaveDate, int price, ReservationStatus status)
        {
            UserId = userId;
            RoomId = roomId;
            ArriveDate = arriveDate;
            LeaveDate = leaveDate;
            Price = price;
            reservationStatus = status;
        }
    }
}