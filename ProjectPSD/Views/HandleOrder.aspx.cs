using ProjectPSD.Controller;
using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class HandleOrder : System.Web.UI.Page
    {
        private TransactionController controller = new TransactionController();

        protected void Page_Load(object sender, EventArgs e)
        {
            var user = Session["user"] as MsUser;
            if (user == null || user.UserRole != "Admin")
            {
                Response.Redirect("HomePage.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            var orders = controller.GetActiveOrders()
                .Select(t => new
                {
                    t.TransactionID,
                    t.UserID,
                    Status = t.TransactionStatus
                })
                .ToList();

            gvOrders.DataSource = orders;
            gvOrders.DataBind();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Action")
            {
                int transactionId = Convert.ToInt32(e.CommandArgument);
                string result = controller.HandleStatusChange(transactionId);

                if (result.StartsWith("Error"))
                {
                    ErrorLbl.Text = result;
                }
                else
                {
                    LoadOrders();
                }
            }
        }

        public static string GetActionText(string status)
        {
            switch (status)
            {
                case "Payment Pending": return "Confirm Payment";
                case "Shipment Pending": return "Ship Package";
                default: return "";
            }
        }

        public static bool IsActionButtonVisible(string status)
        {
            return status == "Payment Pending" || status == "Shipment Pending";
        }
    }
}