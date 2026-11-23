

namespace Models
{
    internal class User : Entity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly BirthDate { get; set;}
        public string Email { get; init; }
        public string Password { get; private set; }

        public User(string firstName, string lastName, DateOnly birthDate, string email, string password):
            base()
        {
            FirstName = firstName;
            LastName = lastName;
            BirthDate = birthDate;
            Email = email;
            Password = password;
        }
    }
}