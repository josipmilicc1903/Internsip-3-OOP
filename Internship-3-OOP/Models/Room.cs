using Enums;

namespace Models
{
    internal class Room : Entity
    {
        public int RoomNumber { get; init; }
        public RoomCategory Category { get; set; }
        public int NightPrice { get; set; }

        public Room(int roomNumber,RoomCategory category, int nightPrice) : base()
        {
            RoomNumber = roomNumber;
            Category = category;
            NightPrice = nightPrice;
        }
    }
}