
namespace Internship_3_OOP.Models
{

    internal class Entity
    {
        public static int NextId = 1;
        public int Id { get; init; }

        public DateTime CreatedAt { get; init; }
        public DateTime LastChanges { get; set; }
        public Entity()
        {
            Id = NextId;
            NextId++;
            CreatedAt = DateTime.Now;
            LastChanges = DateTime.Now;
        }
    }
}