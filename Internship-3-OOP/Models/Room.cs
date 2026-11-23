using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Models
{
    internal class Room : Entity
    {
        public int RoomNumber { get; init; }
        public int Floor { get; init; }

        public RoomCategory Category { get; set; }
        public int NightPrice { get; set; }

        public int Capacity { get; set; }

        public Room(int roomNumber,int floor,RoomCategory category, int nightPrice,int capacity) : base()
        {
            RoomNumber = roomNumber;
            Floor = floor;
            Category = category;
            NightPrice = nightPrice;
            Capacity = capacity;
        }
    }
}