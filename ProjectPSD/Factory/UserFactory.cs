using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class UserFactory
    {
        public static MsUser CreateUser(string username, string email, string password, string gender, DateTime dob, string role = "Customer")
        {
            return new MsUser
            {
                UserEmail = email,
                UserName = username,
                UserPassword = password,
                UserGender = gender,
                UserDOB = dob,
                UserRole = role
            };
        }

    }
}