using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ProjectPSD.Repository
{
    public class JewelRepository
    {
        private Database1Entities2 db = new Database1Entities2();

        public List<MsJewel> GetAllJewels()
        {
            return db.MsJewels.ToList();
        }

        public MsJewel GetJewelById(int id)
        {
            return db.MsJewels
                            .Include("MsCategory")
                            .Include("MsBrand")
                            .FirstOrDefault(j => j.JewelId == id);
        }

        public void InsertJewel(MsJewel jewel)
        {
            db.MsJewels.Add(jewel);
            db.SaveChanges();
        }

        public void UpdateJewel(MsJewel jewel)
        {
            db.Entry(jewel).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();
        }

        public void DeleteJewel(MsJewel jewel)
        {
            db.MsJewels.Remove(jewel);
            db.SaveChanges();
        }

    }
}