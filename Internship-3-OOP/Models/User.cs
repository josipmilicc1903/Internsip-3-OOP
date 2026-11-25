

namespace Internship_3_OOP.Models
{
    internal class User : Entity
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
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

        public void PrintUser()
        {
            Console.WriteLine($"Id {Id} | {FirstName} {LastName} | Birth date: {BirthDate} | Email: {Email}");
        }
    }
}