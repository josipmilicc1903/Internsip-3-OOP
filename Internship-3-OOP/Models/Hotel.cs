
using Internship_3_OOP.Enums;
using Internship_3_OOP.Helpers;
using System.Globalization;

namespace Internship_3_OOP.Models
{
    internal class Hotel : Entity
    {
        public List<Room> Rooms { get; set; }
        public List<Reservation> Reservations { get; set; }
        public List<User> Users { get; set; }
        public List<Staff> StaffMembers { get; set; }
        public List<Shift> Shifts { get; set; }

        public Hotel(List<Room> rooms, List<Reservation> reservations, List<User> users, List<Staff> staffMembers, List<Shift> shifts)
        {
            Rooms = rooms;
            Reservations = reservations;
            Users = users;
            StaffMembers = staffMembers;
            Shifts = shifts;
        }

        public int ReturnUserId(string email, string password)
        {
            User? user = Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            int userId = user?.Id ?? 0;
            return userId;
        }

        public Reservation GetReservationFromId(int resId)
        {
            return Reservations.Where(r => r.Id == resId).ToList()[0];
        }

        public Room GetRoomFromId(int roomId)
        {
            return Rooms.Where(r => r.Id == roomId).ToList()[0];
        }

        public Room GetRoomFromRoomNumber(int roomNum)
        {
            return Rooms.Where(r => r.RoomNumber == roomNum).ToList()[0];
        }


        public List<int> ReturnAvailableRoomsId(List<Reservation> reservations, DateOnly arriveDate, DateOnly leaveDate)
        {
            var roomList = new List<int>();
            var reservationList = reservations.Where(r =>
               arriveDate < DateOnly.FromDateTime(r.LeaveDate) &&
               leaveDate > DateOnly.FromDateTime(r.ArriveDate) &&
               r.reservationStatus == ReservationStatus.Confirmed
           ).ToList();

            foreach (var room in Rooms)
            {
                if (reservationList.Any(r => r.RoomId == room.Id))
                {
                    continue;
                }
                roomList.Add(room.Id);
            }
            return roomList;
        }

        public void PrintRoomsByIdList(List<int> roomIdList)
        {
            foreach(var room in Rooms)
            {
                bool doesContain = roomIdList.Contains(room.Id);
                if (doesContain)
                {
                    int count = room.GetReservationCount(Reservations);
                    room.PrintRoom(count);
                }
            }
        }

        public bool TryGetDate(out DateOnly arriveDate, out DateOnly leaveDate)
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

        public bool TryChooseRoom(DateOnly arriveDate, DateOnly leaveDate, out Room? room)
        {
            room = default;

            var roomIdlist = ReturnAvailableRoomsId(Reservations,arriveDate, leaveDate);
            PrintRoomsByIdList(roomIdlist);
            (bool isTrue, int roomId) = InputHelpers.ChooseRoomIdInput("creating","reservation");

            if (!isTrue)
                return false;

            if (!roomIdlist.Contains(roomId))
            {
                Console.WriteLine("\nError, you have not chose available Id");
                return false;
            }

            room = Rooms.FirstOrDefault(r => r.Id == roomId);

            if (room == null)
            {
                Console.WriteLine("\nError, wrong Id input for reservation");
                return false;
            }

            return true;
        }

        public bool TryChooseUser(out User? user)
        {
            user = null;
            if (! InputHelpers.InputUserId(out int userId))
                return false;

            user = Users.FirstOrDefault(u => u.Id == userId);

            if (user == null) {
                Console.WriteLine("\nError, entered Id does not exist");
                return false;
            }

            return true;
            
        }

        public void PrintReservationList(List<Reservation> reservations)
        {
            foreach(var reservation in reservations)
            {
                var room = Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
                var user = Users.FirstOrDefault(u => u.Id == reservation.UserId);
                if (room != null && user != null)
                {
                    reservation.PrintReservation(user, room);
                }
            }
        }

        public bool IsValidUserReservation(List<Reservation> reservationList, int resId, out Reservation? res)
        {
            var list = reservationList.Where(r => r.Id == resId).ToList();
            if (list.Count > 0)
            {
                res = list[0];
                return true;
            }
            res = null;
            Console.WriteLine("\nError, wrong key entered");
            return false;
        }

        public void PrintUserList(List<User> users)
        {
            foreach (var user in users)
            {
                user.PrintUser();
            }
        }

        public int GetRoomIdFromReservationId(int resId)
        {
            var list = Reservations.Where(r => r.Id == resId).ToList();
            return list[0].RoomId;
        }


        public void SearchRoomsByRoomNumber()
        {
            if (!InputHelpers.GetRoomNumber(out int roomNum))
                return;

            foreach (var room in Rooms)
            {
                if (room.RoomNumber == roomNum)
                {
                    int reservationCount = room.GetReservationCount(Reservations);
                    room.PrintRoom(reservationCount);
                    return;
                }
            }
            Console.WriteLine("\nYou have enntered non existent room number");
        }

        public void SearchRoomsByCategory()
        {

            if (!InputHelpers.GetRoomcategory(out RoomCategory category))
            {
                return;
            }

            foreach (var room in Rooms)
            {
                if (room.Category == category)
                {
                    int reservationCount = room.GetReservationCount(Reservations);
                    room.PrintRoom(reservationCount);

                }
            }
        }

        public void PrintStaffByIdList(List<int> staffIdList)
        {
            foreach(var staff in StaffMembers)
            {
                bool doesContain = staffIdList.Contains(staff.Id);
                if (doesContain)
                    staff.PrintStaff();
            }

        }

        public void PrintStaffList(List<Staff> staffList,bool showId = false)
        {
            foreach(var staff in staffList)
            {
                staff.PrintStaff(showId);
            }
        }

        public bool TryGetStaffs(out List<int> staffIds)
        {
            staffIds = new List<int>();

            if (!ChooseReceptionist(staffIds))
                return false;

            if (!ChooseHouseKeeper(staffIds))
                return false;

            if (!ChooseChef(staffIds))
                return false;

            return true;
        }



        public bool ChooseReceptionist(List<int> staffIds)
        {
            PrintStaffList(StaffMembers.Where(s => s.Job == JobType.Receptionist).ToList(), true);
            if (!InputHelpers.InputStaffId(out int staffIdRec, JobType.Receptionist))
                return false;

            if (!(StaffMembers.Any(s => s.Job == JobType.Receptionist && s.Id == staffIdRec) && !staffIds.Contains(staffIdRec)))
            {
                Console.WriteLine("\nError,entered wrong Id");
                return false;
            }
            staffIds.Add(staffIdRec);
            return true;
        }

        public bool ChooseHouseKeeper(List<int> staffIds)
        {
            for (int i = 0; i < 2; i++)
            {
                PrintStaffList(StaffMembers.Where(s => s.Job == JobType.HouseKeeper && !staffIds.Contains(s.Id)).ToList(), true);
                if (!InputHelpers.InputStaffId(out int staffIdHk, JobType.HouseKeeper))
                    return false;

                if (!(StaffMembers.Any(s => s.Job == JobType.HouseKeeper && s.Id == staffIdHk) && !staffIds.Contains(staffIdHk)))
                {
                    Console.WriteLine("\nError,entered wrong Id");
                    return false;
                }

                staffIds.Add(staffIdHk);
            }
            return true;
        }

        public bool ChooseChef(List<int> staffIds)
        {
            PrintStaffList(StaffMembers.Where(s => s.Job == JobType.Chef).ToList(), true);
            if (!InputHelpers.InputStaffId(out int staffIdChef, JobType.Chef))
                return false;

            if (!(StaffMembers.Any(s => s.Job == JobType.Chef && s.Id == staffIdChef) && !staffIds.Contains(staffIdChef)))
            {
                Console.WriteLine("\nError,entered wrong Id");
                return false;
            }
            staffIds.Add(staffIdChef);
            return true;

        }

        public bool TryGetDateForShift(out DateOnly date)
        {
            date = default;
            Console.Write("Input shift Date: ");
            string strDate = Console.ReadLine();

            if (!Validators.IsGoodDateInput(strDate, out date))
                return false;

            if (Validators.IsPastDate(date))
            {
                Console.WriteLine("\nError, cannot create shift on past date");
                return false;
            }

            return true;
        }

        public bool TryGetShiftName(out ShiftName shift,DateOnly date)
        {
            shift = default;

            if (!InputHelpers.InputShiftName(out ShiftName shiftName))
                return false;

            if(Shifts.Any(s => s.ShiftDate == date && s.ShiftName == shiftName))
            {
                Console.WriteLine("\nError, shift already exists");
                return false;
            }

            shift = shiftName;
            return true;

        }

        public void UpdateReservationStatus()
        {
            foreach(var reservation in Reservations)
            {
                if (reservation.LeaveDate < DateTime.Now && reservation.reservationStatus == ReservationStatus.Confirmed)
                {
                    reservation.reservationStatus = ReservationStatus.Finished;
                }
            }
        }


    }
}
