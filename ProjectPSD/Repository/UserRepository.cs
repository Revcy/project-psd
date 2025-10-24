using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class UserRepository
    {
        private Database1Entities2 db = new Database1Entities2();

        public MsUser GetUser(int id)
        {
            return db.MsUsers.FirstOrDefault(u => u.UserId == id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public MsUser GetUserByCredentials(string username, string password)
        {
            return db.MsUsers.FirstOrDefault(u => u.UserName == username && u.UserPassword == password);
        }
        public bool IsUsernameOrEmailTaken(string username, string email)
        {
            return db.MsUsers.Any(u => u.UserName == username || u.UserEmail == email);
        }


        public void InsertUser(MsUser user)
        {
            int nextId = 1;
            if (db.MsUsers.Any())
            {
                nextId = db.MsUsers.Max(u => u.UserId) + 1;
            }

            user.UserId = nextId;
            db.MsUsers.Add(user);
            db.SaveChanges();
        }
    }
}