

using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Models
{
    internal class Employee : Entity
    {
        public string FirstName { get; init; }
        public string Lastname { get; init; }

        public DateOnly Birthdate { get; init; }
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