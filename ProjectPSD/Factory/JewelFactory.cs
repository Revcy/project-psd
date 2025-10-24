using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ProjectPSD.Factory
{
    public class JewelFactory
    {
        public static MsJewel CreateJewel(string name, int categoryId, int brandId, int price, int releaseYear)
        {
            MsJewel jewel = new MsJewel
            {
                JewelName = name,
                CategoryID = categoryId,
                BrandId = brandId,
                JewelPrice = price,
                JewelReleaseYear = releaseYear
            };

            return jewel;
        }
    }
}