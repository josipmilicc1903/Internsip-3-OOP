

using Enums;

namespace Models
{
    internal class Employee
    {
        string FirstName { get; set; }
        string Lastname { get; set; }

        DateOnly Birthdate { get; set; }
        GenderType Gender { get; init; }

        string JobType { get; set; }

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