using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class CartRepository
    {
        private Database1Entities2 db = new Database1Entities2();

        public Cart GetCartItem(int userId, int jewelId)
        {
            return db.Carts.FirstOrDefault(c => c.UserID == userId && c.JewelID == jewelId);
        }

        public List<Cart> GetUserCart(int userId)
        {
            return db.Carts.Where(c => c.UserID == userId).ToList();
        }

        public void InsertCart(Cart cart)
        {
            db.Carts.Add(cart);
            db.SaveChanges();
        }

        public void UpdateCart(Cart cart)
        {
            db.SaveChanges();
        }

        public void DeleteCartItem(Cart cart)
        {
            db.Carts.Remove(cart);
            db.SaveChanges();
        }

        public void ClearCart(int userId)
        {
            var items = db.Carts.Where(c => c.UserID == userId).ToList();
            db.Carts.RemoveRange(items);
            db.SaveChanges();
        }
    }
}