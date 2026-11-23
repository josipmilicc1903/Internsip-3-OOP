

using Enums;

namespace Models
{
    internal class Employee : Entity
    {
        public string FirstName { get; set; }
        public string Lastname { get; set; }

        public DateOnly Birthdate { get; set; }
        public GenderType Gender { get; init; }

        public string JobType { get; set; }

        public Employee(string firstName, string lastName, DateOnly birthdate, GenderType gender, string jobType)
        {
            FirstName = firstName;
            Lastname = lastName;
            Birthdate = birthdate;
            Gender = gender;
            JobType = jobType;
        }

    }
}