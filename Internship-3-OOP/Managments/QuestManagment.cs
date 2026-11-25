using Internship_3_OOP.Enums;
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
                        Console.WriteLine("Error, wrong input entered");
                        break;
                }
            }
        }

        public void RegisterUser()
        {
            var dataList = InputHelpers.RegistrateUserPage();
            DateOnly birthDate;

            if (Validators.IsEmptyInput(dataList))
                return;

            if (!Validators.IsValidEmail(dataList[3], _hotel.Users))
                return;

            if (!DateOnly.TryParse(dataList[2],out birthDate))
            {
                Console.WriteLine("\nError, wrong date format");
                return;
            }

            if (!Validators.IsVerifiedPassword(dataList[4], dataList[5]))
                return;

            if (!Validators.IsOverAge(birthDate))
                return;

            if (!InputHelpers.IsVerified("create", "user"))
                return;

            _hotel.Users.Add(new User(dataList[1], dataList[2], birthDate, dataList[3], dataList[4]));
            Console.WriteLine("\nUser succesfully created");
            
        }

        public void LogIn()
        {
            while (true)
            {
                (string email, string password) = InputHelpers.LogInInput();
                if (email.ToLower() == "q" || password.ToLower() == "q")
                    break;

                if (Validators.IsverifiedLogin(email, password, _hotel.Users))
                {
                    int userId = _hotel.ReturnUserId(email, password);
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
                        _hotel.PrintReservationList(_hotel.Reservations.Where(r => r.UserId == userId).ToList());
                        break;

                    case ("2"):
                        CreateReservation(userId);
                        break;

                    case ("3"):
                        SearchRoom();
                        break;

                    case ("4"):
                        CancellReservation(userId);
                        break;

                    case ("5"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong input entered\n\n\n");
                        break;
                }


            }

        }

        bool TryGetDate(out DateOnly arriveDate,out DateOnly leaveDate) 
        {
            arriveDate = default;
            leaveDate = default;

            (string strArriveDate, string strLeaveDate) = InputHelpers.InputDates();

            if (!DateOnly.TryParse(strArriveDate, out arriveDate) ||
                !DateOnly.TryParse(strLeaveDate, out leaveDate))
            {
                Console.WriteLine("Error, Wrong date format");
                return false;
            }

            if (!Validators.IsValidReservationDate(arriveDate, leaveDate))
                return false;

            return true;
        }

        bool TryChooseRoom(DateOnly arriveDate,DateOnly leaveDate,out Room? room)
        {
            room = default;

            var roomIdlist = _hotel.ReturnAvailableRoomsId(arriveDate, leaveDate);
            _hotel.PrintRoomsByIdList(roomIdlist);
            (bool isTrue, int roomId) = InputHelpers.ChooseRoomIdInput();

            if (!roomIdlist.Contains(roomId))
            {
                Console.WriteLine("\nError, you have not chose available Id");
                return false;
            }

            if (!isTrue)
                return false;

            room = _hotel.Rooms.FirstOrDefault(r => r.Id == roomId);

            if (room == null)
            {
                Console.WriteLine("\nError, wrong Id input for reservation");
                return false;
            }

            return true;
        }


        public void CreateReservation(int userId)
        {
            if (!TryGetDate(out DateOnly arriveDate, out DateOnly leaveDate))
                return;

            if (!TryChooseRoom(arriveDate, leaveDate, out Room? room))
                return;

            if (!InputHelpers.IsVerified("create", "reservation"))
                return;

            int price = room.NightPrice * (leaveDate.DayNumber - arriveDate.DayNumber);

            _hotel.Reservations.Add(new Reservation(
                userId,
                room.Id,
                arriveDate.ToDateTime(TimeOnly.MinValue),
                leaveDate.ToDateTime(TimeOnly.MinValue),
                price,
                Enums.ReservationStatus.Confirmed
            ));

            Console.WriteLine($"\nReservation succesfully made, Price: {price} Euro ");
        }

        void SearchRoom()
        {
            while (true)
            {
                string input = Pages.SearchRoomMenu();

                switch (input)
                {
                    case ("1"):
                        SearchRoomsByRoomNumber();
                        break;

                    case ("2"):
                        SearchRoomsByCategory();
                        break;

                    case ("3"):
                        return;

                    default:
                        Console.WriteLine("Error, wrong key entered");
                        break;

                }
            }
        }

        public void SearchRoomsByRoomNumber()
        {
            if(!InputHelpers.GetRoomNumber(out int roomNum)){
                return;
            }

            foreach(var room in _hotel.Rooms)
            {
                if (room.RoomNumber == roomNum)
                {
                    int reservationCount = room.GetReservationCount(_hotel.Reservations);
                    room.PrintRoom(reservationCount);
                    break;
                }
            }
        }

        public void SearchRoomsByCategory()
        {

            if(!InputHelpers.GetRoomcategory(out RoomCategory category)){
                return;
            }

            foreach (var room in _hotel.Rooms)
            {
                if (room.Category == category)
                {
                    int reservationCount = room.GetReservationCount(_hotel.Reservations);
                    room.PrintRoom(reservationCount);
                    
                }
            }
        }

        public void CancellReservation(int userId)
        {
            var list = _hotel.Reservations.Where(r => r.reservationStatus == ReservationStatus.Confirmed && r.UserId == userId).ToList();

            if (list.Count == 0)
            {
                Console.WriteLine("You don't have any Confirmed reservations");
                return;
            }

            _hotel.PrintReservationList(list);

            if (!InputHelpers.InputReservationId(out int resId))
                return;

            if (!_hotel.IsValidUserReservation(list, resId, out Reservation? res))
                return;

            if (res == null)
                return;

            if (!Validators.IsReservationChangable(res, "cancell"))
                return;

            if (!InputHelpers.IsVerified("cancell", "reservation"))
                return;

            res.reservationStatus = ReservationStatus.Cancelled;
            res.LastChanges = DateTime.Now;
            Console.WriteLine("\nReservation cancelled");

        }



    }
}