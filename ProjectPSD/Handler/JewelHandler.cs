using ProjectPSD.Factory;
using ProjectPSD.Models;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class JewelHandler
    {
        private JewelRepository repo = new JewelRepository();

        public List<MsJewel> GetAllJewels()
        {
            return repo.GetAllJewels();
        }

        public MsJewel GetJewelById(int id)
        {
            return repo.GetJewelById(id);
        }

        public string InsertJewel(string name, int categoryId, int brandId, int price, int releaseYear)
        {
            if (name.Length < 3 || name.Length > 25)
                return "Error: Jewel name must be between 3 and 25 characters.";

            if (price <= 25)
                return "Error: Price must be greater than $25.";

            if (releaseYear >= System.DateTime.Now.Year)
                return "Error: Release year must be less than current year.";

            MsJewel jewel = JewelFactory.CreateJewel(name, categoryId, brandId, price, releaseYear);

            repo.InsertJewel(jewel);
            return "Success: Jewel added successfully.";
        }

        public string UpdateJewel(int id, string name, int categoryId, int brandId, int price, int releaseYear)
        {
            if (name.Length < 3 || name.Length > 25)
                return "Error: Jewel name must be between 3 and 25 characters.";

            if (price <= 25)
                return "Error: Price must be greater than $25.";

            if (releaseYear >= System.DateTime.Now.Year)
                return "Error: Release year must be less than current year.";

            MsJewel jewel = repo.GetJewelById(id);
            if (jewel == null) return "Error: Jewel not found.";

            jewel.JewelName = name;
            jewel.CategoryID = categoryId;
            jewel.BrandId = brandId;
            jewel.JewelPrice = price;
            jewel.JewelReleaseYear = releaseYear;

            repo.UpdateJewel(jewel);
            return "Success: Jewel updated.";
        }

        public string DeleteJewel(int id)
        {
            MsJewel jewel = repo.GetJewelById(id);
            if (jewel == null)
                return "Error: Jewel not found.";

            repo.DeleteJewel(jewel);
            return "Success: Jewel deleted.";
        }
    }
}