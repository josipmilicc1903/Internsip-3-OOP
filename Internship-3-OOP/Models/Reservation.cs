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

        




    }
}