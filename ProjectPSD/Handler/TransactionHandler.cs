using ProjectPSD.Factory;
using ProjectPSD.Models;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class TransactionHandler
    {
        private TransactionRepository repo = new TransactionRepository();

        public List<TransactionHeader> GetActiveOrders()
        {
            return repo.GetActiveOrders();
        }

        public TransactionHeader GetTransaction(int id)
        {
            return repo.GetById(id);
        }

        public string UpdateOrderStatus(int transactionId)
        {
            var transaction = repo.GetById(transactionId);
            if (transaction == null)
                return "Error: Transaction not found.";

            switch (transaction.TransactionStatus)
            {
                case "Payment Pending":
                    transaction.TransactionStatus = "Shipment Pending";
                    break;
                case "Shipment Pending":
                    transaction.TransactionStatus = "Arrived";
                    break;
                default:
                    return "Error: Invalid transition.";
            }

            repo.Update();
            return "Success: Status updated.";
        }

        public string CreateTransaction(int userId, string paymentMethod, List<Cart> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
            {
                return "Error: Cart is empty.";
            }

            int newTransactionId = repo.GetNextTransactionId();

            var header = TransactionFactory.CreateTransaction(newTransactionId, userId, paymentMethod);

            foreach (var item in cartItems)
            {
                var detail = new TransactionDetail
                {
                    TransactionID = newTransactionId,
                    JewelID = item.JewelID,
                    Quantity = item.Quantity
                };
                header.TransactionDetails.Add(detail);
            }

            repo.Insert(header);
            new CartRepository().ClearCart(userId);

            return "Success: Checkout complete.";
        }
    }
}