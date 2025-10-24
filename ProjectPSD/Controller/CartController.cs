using ProjectPSD.Handler;
using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class CartController
    {
        private CartHandler handler = new CartHandler();

        public List<Cart> GetCart(int userId)
        {
            return handler.GetUserCart(userId);
        }

        public string AddItem(int userId, int jewelId)
        {
            return handler.AddToCart(userId, jewelId);
        }

        public string UpdateItem(int userId, int jewelId, int quantity)
        {
            return handler.UpdateCartItem(userId, jewelId, quantity);
        }

        public string RemoveItem(int userId, int jewelId)
        {
            return handler.RemoveFromCart(userId, jewelId);
        }

        public void Clear(int userId)
        {
            handler.ClearCart(userId);
        }
    }
}