using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class TransactionRepository
    {
        private Database1Entities2 db = new Database1Entities2();

        public List<TransactionHeader> GetActiveOrders()
        {
            return db.TransactionHeaders
                .Where(t => t.TransactionStatus != "Done" && t.TransactionStatus != "Rejected")
                .ToList();
        }

        public TransactionHeader GetById(int id)
        {
            return db.TransactionHeaders.FirstOrDefault(t => t.TransactionID == id);
        }

        public int GetNextTransactionId()
        {
            return db.TransactionHeaders.Any() ? db.TransactionHeaders.Max(t => t.TransactionID) + 1 : 1;
        }

        public void Insert(TransactionHeader header)
        {
            db.TransactionHeaders.Add(header);
            db.SaveChanges();
        }

        public void Update()
        {
            db.SaveChanges();
        }
    }
}