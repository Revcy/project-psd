using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class CartFactory
    {
        public static Cart CreateCart(int userId, int jewelId, int quantity)
        {
            return new Cart
            {
                UserID = userId,
                JewelID = jewelId,
                Quantity = quantity
            };
        }
    }
}