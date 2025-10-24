using ProjectPSD.Factory;
using ProjectPSD.Models;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class CartHandler
    {
        private CartRepository repo = new CartRepository();

        public List<Cart> GetUserCart(int userId)
        {
            return repo.GetUserCart(userId);
        }

        public string AddToCart(int userId, int jewelId)
        {
            var existing = repo.GetCartItem(userId, jewelId);

            if (existing != null)
            {
                existing.Quantity += 1;
                repo.UpdateCart(existing);
            }
            else
            {
                var newCart = CartFactory.CreateCart(userId, jewelId, 1);
                repo.InsertCart(newCart);
            }

            return "Success: Added to cart.";
        }

        public string UpdateCartItem(int userId, int jewelId, int quantity)
        {
            var item = repo.GetCartItem(userId, jewelId);
            if (item == null)
                return "Error: Cart item not found.";

            if (quantity < 1)
                return "Error: Quantity must be greater than 0.";

            item.Quantity = quantity;
            repo.UpdateCart(item);
            return "Success: Cart updated.";
        }

        public string RemoveFromCart(int userId, int jewelId)
        {
            var item = repo.GetCartItem(userId, jewelId);
            if (item == null)
                return "Error: Item not found.";

            repo.DeleteCartItem(item);
            return "Success: Removed.";
        }

        public void ClearCart(int userId)
        {
            repo.ClearCart(userId);
        }
    }
}