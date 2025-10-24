using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class TransactionFactory
    {
        public static TransactionHeader CreateTransaction(int transactionId, int userId, string paymentMethod)
        {
            return new TransactionHeader
            {
                TransactionID = transactionId,
                UserID = userId,
                TransactionDate = DateTime.Now,
                PaymentMethod = paymentMethod,
                TransactionStatus = "Payment Pending"
            };
        }
    }
}