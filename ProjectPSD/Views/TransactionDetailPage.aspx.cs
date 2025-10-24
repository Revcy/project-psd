using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class TransactionDetailPage : System.Web.UI.Page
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
                if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out int transactionId))
                {
                    ErrorLbl.Text = "Invalid transaction ID.";
                    return;
                }

                LoadTransactionDetails(transactionId);
            }
        }

        private void LoadTransactionDetails(int transactionId)
        {
            var transaction = db.TransactionHeaders.FirstOrDefault(t => t.TransactionID == transactionId && t.UserID == user.UserId);
            if (transaction == null)
            {
                ErrorLbl.Text = "Transaction not found or unauthorized access.";
                return;
            }

            lblTransactionID.Text = transactionId.ToString();

            var details = db.TransactionDetails
                .Where(td => td.TransactionID == transactionId)
                .Select(td => new
                {
                    td.MsJewel.JewelName,
                    td.Quantity
                })
                .ToList();

            gvDetails.DataSource = details;
            gvDetails.DataBind();
        }
    }
}