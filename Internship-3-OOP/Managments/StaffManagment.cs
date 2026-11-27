using System;
using System.Collections.Generic;
using System.Text;
using Internship_3_OOP.Models;
using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;

namespace Internship_3_OOP.Managments
{
    internal class StaffManagment
    {
        Hotel _hotel;

        public StaffManagment(Hotel hotel)
        {
            _hotel = hotel;
        }

        public void RunStaffManagment()
        {
            while (true)
            {
                string input = Pages.StaffManagmentPage();

                switch (input)
                {
                    case ("1"):
                        PrintAllShifts();
                        break;

                    case ("2"):
                        CreateNewShift();
                        break;

                    case ("3"):
                        AddNewStaffMember();
                        break;

                    case ("4"):
                        return;

                    default:
                        Console.WriteLine("\nError, wrong key input");
                        break;
                }
            }
        }

        public void PrintAllShifts()
        {
            foreach(var shift in _hotel.Shifts)
            {
                Console.WriteLine($"Shift: {shift.ShiftName}   {shift.ShiftDate}\n");
                _hotel.PrintStaffByIdList(shift.StaffMembersId);
                Console.WriteLine("\n\n\n");
            }
        }


        public void CreateNewShift()
        {
            if (!_hotel.TryGetDateForShift(out DateOnly date))
                return;

            if (!_hotel.TryGetShiftName(out ShiftName shiftName, date))
                return;

            if (!_hotel.TryGetStaffs(out List<int> staffIds))
                return;

            if (Validators.HasUserShift(_hotel.Shifts, date, staffIds))
            {
                Console.WriteLine("Error, Worker already works shift that day");
                return;
            }

            if (!InputHelpers.IsVerified("create", "shift"))
                return;

            var shift = new Shift(shiftName, date, staffIds);

            _hotel.Shifts.Add(shift);

            Console.WriteLine("\nShift succesfully created");
        }

        public void AddNewStaffMember()
        {
            List<JobType> jobs = Enum.GetValues<JobType>().ToList();
            List <string> dataList = InputHelpers.AddStaffInput(jobs);

            if(!InputHelpers.IsGoodStaffInputAdd(dataList, out var data))
                return;

            if (!InputHelpers.IsVerified("add", "staff"))
                return;


            Staff staff = new Staff(dataList[0], dataList[1], data.birthDate, data.gender, data.jobType);
            _hotel.StaffMembers.Add(staff);
            Console.WriteLine("\nStaff member succesfully added");
        }


    }
}
