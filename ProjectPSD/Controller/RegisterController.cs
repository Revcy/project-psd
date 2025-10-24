using ProjectPSD.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class RegisterController
    {
        private UserHandler handler = new UserHandler();

        public string Register(string username, string email, string password, string confirmPassword, string gender, string dobStr)
        {
            return handler.RegisterUser(username, email, password, confirmPassword, gender, dobStr);
        }
    }
}