using ProjectPSD.Handler;
using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class ProfileController
    {
        private UserHandler handler = new UserHandler();

        public MsUser GetUserById(int userId)
        {
            return handler.FetchUser(userId);
        }

        public string UpdateProfile(int userId, string username, string email, string gender,
                                    string oldPassword, string newPassword, string confirmPassword,
                                    string dob)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                return "Error: Username and Email cannot be empty.";
            }

            return handler.UpdateUser(userId, username, email, gender, oldPassword, newPassword, confirmPassword, dob);
        }
    }
}