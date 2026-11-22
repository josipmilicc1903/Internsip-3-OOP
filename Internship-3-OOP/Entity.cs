


internal class Entity
{
    public static int NextId = 1;
    public int Id {get; init;}

    DateTime CreatedAt {get; init;}
    DateTime LastChanges {get; set;}
    public Entity()
    {
        Id = NextId;
        NextId++;
        CreatedAt = DateTime.Now;
        LastChanges = DateTime.Now;
    }
}