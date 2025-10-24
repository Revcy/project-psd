using ProjectPSD.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ProjectPSD.Models;

namespace ProjectPSD.Controller
{
    public class LoginController
    {
        private readonly UserHandler handler = new UserHandler();

        public string Login(string username, string password, bool rememberMe, out MsUser loggedInUser)
        {
            loggedInUser = null;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return "Error: Username or Password cannot be empty.";
            }

            var user = handler.Authenticate(username, password);
            if (user == null)
            {
                return "Error: Invalid Username or Password.";
            }

            loggedInUser = user;
            return "Success: Login successful.";
        }
    }
}