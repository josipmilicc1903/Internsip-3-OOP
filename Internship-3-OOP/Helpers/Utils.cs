using Internship_3_OOP.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Internship_3_OOP.Helpers
{
    internal static class Utils
    {
        public static int ReturnId(string email, string password, List<User> users)
        {
            User? user = users.FirstOrDefault(u => u.Email == email && u.Password == password);
            int userId = user?.Id ?? 0;
            return userId;
        }

    }
}
