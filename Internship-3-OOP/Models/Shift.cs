using Internship_3_OOP.Enums;

namespace Internship_3_OOP.Models
{
    internal class Shift : Entity
    {
        public ShiftName ShiftName { get; init; }

        public DateOnly ShiftDate { get; init; }
        public List<int> EmployeesId { get; set; } = new List<int>();

        public Shift(ShiftName name, DateOnly shiftDate, List<int> employeeId)
        {
            ShiftName = name;
            ShiftDate = shiftDate;
            EmployeesId = employeeId;
        }

    }
}