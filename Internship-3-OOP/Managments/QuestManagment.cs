using Internship_3_OOP.Helpers;
using Internship_3_OOP.Models;



namespace Internship_3_OOP.Managments
{
    internal class QuestManagment
    {
        Hotel _hotel;

        public QuestManagment(Hotel hotel)
        {
            _hotel = hotel;
        }

        public void RunQuestmanagment()
        {
            while (true)
            {
                string input = Pages.PrintQuestLoginMenu();

                switch (input)
                {
                    case ("1"):
                        RegisterUser();
                        break;

                    case ("2"):
                        LogIn();
                        break;

                    case ("3"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong input entered\n\n\n");
                        break;
                }
            }
        }

        public void RegisterUser()
        {
            var dataList = InputHelpers.RegistrateUserPage();
            DateOnly birthDate;

            if (Validators.IsEmptyInput(dataList))
            {
                return;
            }

            if (!Validators.IsValidEmail(dataList[3], _hotel.Users))
            {
                return;
            }

            if (!DateOnly.TryParse(dataList[2],out birthDate))
            {
                Console.WriteLine("\nError, wrong date format");
                return;
            }

            if (!Validators.IsVerifiedPassword(dataList[4], dataList[5]))
            {
                return;
            }

            if (!Validators.IsOverAge(birthDate))
            {
                Console.WriteLine("\nError, User is underage");
                return;
            }

            if (!InputHelpers.IsVerified("create", "user"))
            {
                return;
            }

            _hotel.Users.Add(new User(dataList[1], dataList[2], birthDate, dataList[3], dataList[4]));
            Console.WriteLine("\nUser succesfully created");
            
        }

        public void LogIn()
        {
            while (true)
            {
                (string email, string password) = InputHelpers.LogInInput();
                if(email.ToLower() == "q" || password.ToLower() == "q")
                {
                    break;
                }

                if (Validators.IsverifiedLogin(email, password, _hotel.Users))
                {
                    int userId = Utils.ReturnId(email, password, _hotel.Users);
                    Console.WriteLine("\nLog in succesfull");
                    RunQuestManagmentPage(userId);
                    break;
                    
                }
            }
        }

        public void RunQuestManagmentPage(int userId)
        {
            while (true)
            {
                string input = Pages.PrintQuestManagmentMenu();

                switch (input)
                {
                    case ("1"):
                        break;

                    case ("2"):
                        CreateReservation(userId);
                        break;

                    case ("3"):
                        return;

                    case ("4"):
                        break;

                    case ("5"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong input entered\n\n\n");
                        break;
                }


            }

        }

        public void CreateReservation(int userId) 
        {
            (string strArriveDate, string strLeaveDate) = InputHelpers.InputDates();
            DateOnly arriveDate;
            DateOnly leaveDate;

            if(!DateOnly.TryParse(strArriveDate,out arriveDate)) {
                Console.WriteLine("Error, Wrong date format");
                return;
            }

            if (!DateOnly.TryParse(strArriveDate, out leaveDate))
            {
                Console.WriteLine("Error, Wrong date format");
                return;
            }

            if (!Validators.IsValidReservationdate(arriveDate, leaveDate))
            {
                return;
            }

            Console.WriteLine("yea");


        }


    }
}