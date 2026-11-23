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
                        Console.WriteLine("Erorr, wrong input entered\n\n\n");
                        break;
                }
            }
        }

        public void RegisterUser()
        {
            var dataList = Pages.RegistrateUserPage();
            if (IsVerifiedPassword(dataList[4], dataList[5]))
            {
                
            }


        }
        public bool IsVerifiedPassword(string password1,string password2)
        {
            bool isTrue = password1 == password2 ? true : false;
            return isTrue;
        }

    }
}