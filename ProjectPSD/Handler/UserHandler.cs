using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using ProjectPSD.Factory;
using ProjectPSD.Models;
using ProjectPSD.Repository;

namespace ProjectPSD.Handler
{
    public class UserHandler
    {
        private UserRepository repo = new UserRepository();

        public MsUser FetchUser(int userId)
        {
            return repo.GetUser(userId);
        }

        public string UpdateUser(int userId, string username, string email, string gender,
                         string oldPwd, string newPwd, string confirmPwd, string dobStr)
        {
            MsUser user = repo.GetUser(userId);
            if (user == null) return "Error: User not found.";



            if (string.IsNullOrEmpty(oldPwd) && string.IsNullOrEmpty(newPwd) && string.IsNullOrEmpty(confirmPwd))
            {
                    return "Error: Cannot be empty.";
            }

            if (!string.IsNullOrEmpty(oldPwd) || !string.IsNullOrEmpty(newPwd) || !string.IsNullOrEmpty(confirmPwd))
            {
                if (string.IsNullOrEmpty(oldPwd))
                    return "Error: Old password must be filled to change password.";

                if (oldPwd != user.UserPassword)
                    return "Error: Old password is incorrect.";

                if (string.IsNullOrEmpty(newPwd) || string.IsNullOrEmpty(confirmPwd))
                    return "Error: New password and confirmation must be filled.";

                if (newPwd.Length < 8 || newPwd.Length > 25 || !Regex.IsMatch(newPwd, @"^[a-zA-Z0-9]+$"))
                    return "Error: New password must be 8-25 alphanumeric characters.";

                if (newPwd != confirmPwd)
                    return "Error: Confirmation password must match new password.";

                user.UserPassword = newPwd;
            }

            repo.Save();
            return "Success: Profile updated successfully!";
        }

        public MsUser Authenticate(string username, string password)
        {
            return repo.GetUserByCredentials(username, password);
        }
        public string RegisterUser(string username, string email, string password, string confirmPassword, string gender, string dobStr)
        {

            if (username.Length < 3 || username.Length > 25)
            {
                return "Error: Username must be 3–25 characters.";
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Error: Email must be in a valid format.";
            }

            if (repo.IsUsernameOrEmailTaken(username, email))
            {
                return "Error: Username or Email already exists!";
            }

            

            if (password.Length < 8 || username.Length > 20 || !Regex.IsMatch(password, @"^[a-zA-Z0-9]+$"))
            {
                return "Error: Password must be 8-20 alphanumeric characters.";
            }

            if (password != confirmPassword)
            {
                return "Error: Password and Confirm Password do not match!";
            }

            if (gender != "Male" && gender != "Female")
            {
                return "Error: Gender must be selected.";
            }

            if (!DateTime.TryParse(dobStr, out DateTime dob))
            {
                return "Error: Invalid date of birth.";
            }

            DateTime minAllowedDob = new DateTime(2010, 1, 1);
            if (dob >= minAllowedDob)
            {
                return "Error: Date of birth must be earlier than 01/01/2010.";
            }

            var user = UserFactory.CreateUser(username, email, password, gender, dob);
            repo.InsertUser(user);

            return "Success: Registration complete.";
        }

    }
}