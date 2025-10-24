using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class MyOrdersPage : System.Web.UI.Page
    {
        private Database1Entities2 db = new Database1Entities2();
        private MsUser user;

        protected void Page_Load(object sender, EventArgs e)
        {
            user = Session["user"] as MsUser;
            if (user == null || user.UserRole != "Customer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            var orders = db.TransactionHeaders
                .Where(th => th.UserID == user.UserId)
                .OrderByDescending(th => th.TransactionDate)
                .Select(th => new
                {
                    th.TransactionID,
                    th.TransactionDate,
                    th.PaymentMethod,
                    th.TransactionStatus
                })
                .ToList();

            gvOrders.DataSource = orders;
            gvOrders.DataBind();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int transactionId = Convert.ToInt32(e.CommandArgument);
            var transaction = db.TransactionHeaders.FirstOrDefault(t => t.TransactionID == transactionId);

            if (transaction == null || transaction.UserID != user.UserId)
            {
                ErrorLbl.Text = "Invalid transaction.";
                return;
            }

            if (e.CommandName == "View")
            {
                Response.Redirect("TransactionDetailPage.aspx?id=" + transactionId);
            }
            else if (e.CommandName == "Confirm")
            {
                transaction.TransactionStatus = "Done";
                db.SaveChanges();
                LoadOrders();
            }
            else if (e.CommandName == "Reject")
            {
                transaction.TransactionStatus = "Rejected";
                db.SaveChanges();
                LoadOrders();
            }
        }
    }
}