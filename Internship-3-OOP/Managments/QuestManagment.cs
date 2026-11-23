using Internship_3_OOP.ClassHelpers;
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
                string input = Menus.PrintQuestManagmentMenu();

                switch (input)
                {
                    case ("1"):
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

    }
}