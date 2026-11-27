

using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Models
{
    internal class Staff : Entity
    {
        public string FirstName { get; init; }
        public string Lastname { get; init; }

        public DateOnly Birthdate { get; init; }
        public GenderType Gender { get; init; }

        public JobType Job { get; set; }

        public Staff(string firstName, string lastName, DateOnly birthdate, GenderType gender,  JobType job)
        {
            FirstName = firstName;
            Lastname = lastName;
            Birthdate = birthdate;
            Gender = gender;
            Job = job;
        }

        public void PrintStaff(bool showId = false)
        {
            if(showId)
                Console.WriteLine($"Id:{Id}  {Job}: {FirstName} {Lastname} ({Birthdate})");

            else
                Console.WriteLine($"{Job}: {FirstName} {Lastname} ({Birthdate})");

        }

    }
}