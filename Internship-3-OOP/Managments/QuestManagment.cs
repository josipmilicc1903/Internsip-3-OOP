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
                string input = Pages.PrintQuestManagmentMenu();

                switch (input)
                {
                    case ("1"):
                        RegisterUser();
                        break;

                    case ("2"):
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
            var dataList = Pages.RegistrateUserPage();
            DateOnly birthDate;

            if (!DateOnly.TryParse(dataList[2],out birthDate))
            {
                Console.WriteLine("\nError, wrong date format");
                return;
            }

            if (!Validators.IsVerifiedPassword(dataList[4], dataList[5]))
            {
                return;
            }

            if (!InputHelpers.IsVerified("create", "user")){
                return;
            }

            if (!Validators.IsOverAge(birthDate))
            {
                Console.WriteLine("\nError, User is underage");
                return;
            }

            if (!Validators.IsValidEmail(dataList[3], _hotel.Users))
            {
                return;

            }

            _hotel.Users.Add(new User(dataList[1], dataList[2], birthDate, dataList[3], dataList[4]));
            Console.WriteLine("\nUser succesfully created");
            
           
        }

    }
}