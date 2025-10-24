using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ProjectPSD.Handler;
using ProjectPSD.Dataset;

namespace ProjectPSD.Controller
{
    public class TransactionController
    {
        private TransactionHandler handler = new TransactionHandler();

        public List<TransactionHeader> GetActiveOrders()
        {
            return handler.GetActiveOrders();
        }

        public string HandleStatusChange(int transactionId)
        {
            return handler.UpdateOrderStatus(transactionId);
        }

        public string CreateTransaction(int userId, string paymentMethod, List<Cart> cartItems)
        {
            return handler.CreateTransaction(userId, paymentMethod, cartItems);
        }

        public DataSet1 GetCrystalReportData()
        {
            var ds = new DataSet1();

            using (var db = new Database1Entities2())
            {
                var completedTransactions = db.TransactionHeaders
                    .Where(t => t.TransactionStatus == "Done")
                    .ToList();

                foreach (var t in completedTransactions)
                {
                    int grandTotal = t.TransactionDetails.Sum(d => d.Quantity * d.MsJewel.JewelPrice);

                    var headerRow = ds.TransactionHeader.AddTransactionHeaderRow(
                        t.TransactionID.ToString(),
                        t.UserID.ToString(),
                        t.TransactionDate.ToShortDateString(),
                        t.PaymentMethod,
                        t.TransactionStatus,
                        grandTotal
                    );

                    foreach (var d in t.TransactionDetails)
                    {
                        ds.TransactionDetail.AddTransactionDetailRow(
                            headerRow,
                            d.JewelID.ToString(),
                            d.Quantity.ToString(),
                            d.MsJewel.JewelPrice.ToString(),
                            d.Quantity * d.MsJewel.JewelPrice
                        );
                    }
                }
            }

            return ds;
        }


    }
}