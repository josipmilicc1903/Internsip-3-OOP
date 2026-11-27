using Internship_3_OOP.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Internship_3_OOP.Helpers
{
    internal static class InputHelpers
    {

       public static bool IsVerified(string var1, string var2)
        {
            Console.Write($"\nAre you sure you want to {var1} {var1} (y/n): ");
            string input=Console.ReadLine();

            if(input == "y")
            {
                return true;
            }
            Console.WriteLine($"\n{var1} {var2} cancelled");
            return false;


        }


        public static string ReturnInput(string template)
        {
            Console.WriteLine("\n\n\n");
            Console.WriteLine(template);
            Console.Write("Input: ");
            string option = Console.ReadLine();
            Console.WriteLine("");
            return option;
        }

        public static (string email, string password) LogInInput()
        {
            Console.Write("\n\nEnter Email or Q for exit: ");
            string email = Console.ReadLine();

            Console.Write("\nEnter Password or Q for exit: ");
            string password = Console.ReadLine();

            return (email, password);
        }


        public static List<string> RegistrateUserPage()
        {
            Console.Write("\nEnter User First name: ");
            string firstName = Console.ReadLine();

            Console.Write("\nEnter User Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("\nEnter date of Birth: ");
            string birthDate = Console.ReadLine();

            Console.Write("\nEnter Email: ");
            string email = Console.ReadLine();

            Console.Write("\nEnter Password: ");
            string password = Console.ReadLine();

            Console.Write("\nEnter password again: ");
            string password2 = Console.ReadLine();

            var dataList = new List<string> { firstName.Trim(), lastName.Trim(), birthDate, email.Trim(), password, password2 };
            return dataList;
        }

        public static (string arriveDate, string leaveDate) InputDates()
        {
            Console.Write("\nInput arrive date: ");
            string arriveDate = Console.ReadLine();

            Console.Write("\nInput leave date: ");
            string leaveDate = Console.ReadLine();

            return (arriveDate, leaveDate);

        }

        public static (bool isTrue,int roomId) ChooseRoomIdInput(string var1, string var2)
        {
            Console.Write("\nChoose room by Id or Q to quit: ");
            string input = Console.ReadLine();
            if(int.TryParse(input,out int result)){
                return (true, result);
            }
            else
            {
                if(input.ToLower() == "q")
                {
                    Console.WriteLine($"\n{var1} {var2} stopped");
                    return (false,0);
                }
                Console.WriteLine("\nError, you have to enter number");
                
            }
            return (false, 0);
        }

        public static bool GetRoomNumber(out int roomNum)
        {
            Console.Write("\nEnter Room number: ");
            string roomNumber = Console.ReadLine();

            roomNum = 0;

            if (!int.TryParse(roomNumber, out roomNum))
            {
                Console.WriteLine("Eror, Enter number");
                return false; ;
            }

            return true;
        }

        public static bool GetRoomcategory(out RoomCategory category)
        {
            Console.Write("Enter Category (Standard,Deluxe,Suite): ");
            string inputCategory = Console.ReadLine();

            if (!Enum.TryParse<RoomCategory>(inputCategory, true, out category))
            {
                Console.WriteLine("\nError, Wrong input");
                return false;
            }

            return true;
        }

        public static bool InputReservationId(out int resId)
        {
            Console.Write("\nInput Registration Id or Q to quit: ");
            string strResId = Console.ReadLine();

            if(!int.TryParse(strResId,out resId))
            {
                Console.WriteLine("\nExiting, didnt entered Id");
                return false;
            }
            return true;
        }

        public static bool InputUserId(out int userId)
        {
            Console.Write("\nInput User Id or Q to quit: ");
            string strResId = Console.ReadLine();

            if (!int.TryParse(strResId, out userId))
            {
                Console.WriteLine("\nExiting, didnt entered Id");
                return false;
            }
            return true;
        }

        public static List<string> AddRoomInput(List<RoomCategory> categories)
        {
            Console.Write("\nEnter new Room number: ");
            string roomNumber = Console.ReadLine();

            Console.Write("\nEnter floor: ");
            string floor = Console.ReadLine();

            Utils.PrintAllRoomCategories(categories);

            Console.Write("\nEnter Room category: ");
            string category = Console.ReadLine();

            Console.Write("\nEnter price per night: ");
            string priceOneNight = Console.ReadLine();

            Console.Write("\nEnter Room capacity: ");
            string capacity = Console.ReadLine();


            return new List<string> {roomNumber.Trim(),floor.Trim(),category.Trim(),priceOneNight.Trim(),capacity.Trim()};
        }


        public static bool IsGoodRoomInputAdd(List<string> dataList,out (int roomNum,int floor,RoomCategory category,int capacity, int price) data)
        {
            data = (0, 0, RoomCategory.Standard, 0, 0);

            if (!int.TryParse(dataList[0], out int roomNum))
            {
                Console.WriteLine("\nError, Enter number for room number");
                return false; 
            }

            if (!int.TryParse(dataList[1], out int floor))
            {
                Console.WriteLine("\nError, Enter number for floor");
                return false; 
            }

            if (!Enum.TryParse(dataList[2], true, out RoomCategory category) ||
                !Enum.IsDefined(category))
            {
                Console.WriteLine("\nError, Enter valid category for room");
                return false;
            }

            if (!int.TryParse(dataList[3], out int price))
            {
                Console.WriteLine("\nError, Enter number for price");
                return false;
            }

            if (!int.TryParse(dataList[4], out int capacity))
            {
                Console.WriteLine("\nError, Enter number for room capacity");
                return false; 
            }

            data = (roomNum, floor, category,price, capacity);
            return true;
        }


        public static List<string> AddStaffInput(List<JobType> jobs)
        {
            Console.Write("\nEnter staff First name: ");
            string firstName = Console.ReadLine();

            Console.Write("\nEnter staff Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("\nEnter staff date of birth: ");
            string birthDate = Console.ReadLine();

            Console.Write("\nEnter staff gender: ");
            string gender = Console.ReadLine();

            Utils.PrintAllJobTypes(jobs);

            Console.Write("\nEnter staff job type: ");
            string jobType = Console.ReadLine();


            return new List<string> { firstName.Trim(), lastName.Trim(), birthDate.Trim(), gender.Trim(), jobType.Trim() };

        }

        public static bool IsGoodStaffInputAdd(List <string> dataList,out (DateOnly birthDate,GenderType gender,JobType jobType) data)
        {
            data = (default, GenderType.Male, JobType.Chef);

            if (!Validators.IsGoodDateInput(dataList[2],out DateOnly date))
                return false;

            if (!Validators.IsOverCertainAge(date, 15))
            {
                Console.WriteLine("\nError, person is not over 15");
                return false;
            }

            if(!Enum.TryParse<GenderType>(dataList[3], true, out GenderType gender)
                 || !Enum.IsDefined(gender))
            {
                Console.WriteLine("\nError, invalid gender");
                return false;
            }

            if (!Enum.TryParse<JobType>(dataList[4], true, out JobType job)
                || !Enum.IsDefined(job))
            {
                Console.WriteLine("\nError, invalid job type");
                return false;
            }
            data = (date, gender, job);
            return true;
        }

        public static bool InputStaffId(out int staffId,JobType job)
        {
            Console.Write($"\nInput {job} Staff Id or Q to quit: ");
            string strStaffId = Console.ReadLine();
            Console.WriteLine("");

            if (!int.TryParse(strStaffId, out staffId))
            {
                Console.WriteLine("\nExiting, didnt entered Id");
                return false;
            }
            return true;
        }

        public static bool InputShiftName(out ShiftName shiftName)
        {
            List<ShiftName> shiftNames = Enum.GetValues<ShiftName>().ToList();
            Utils.PrintAllShiftNames(shiftNames);

            Console.Write("\nInput shift name: ");
            string strShiftName = Console.ReadLine();

            if (!Enum.TryParse<ShiftName>(strShiftName, true, out shiftName) || !Enum.IsDefined(shiftName))
            {
                Console.WriteLine("\nError, you entered non existent shift name");
                return false;
            }

            return true;
        }

    }
}
