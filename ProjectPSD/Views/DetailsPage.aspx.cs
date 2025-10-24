using ProjectPSD.Controller;
using ProjectPSD.Handler;
using ProjectPSD.Models;
using System;

namespace ProjectPSD.Views
{
    public partial class DetailsPage : System.Web.UI.Page
    {
        private JewelHandler handler = new JewelHandler();
        private CartController cartController = new CartController();
        private int jewelId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out jewelId))
                {
                    ErrorLbl.Text = "Invalid or missing jewel ID.";
                    return;
                }

                jewelId = int.Parse(Request.QueryString["id"]);
                LoadDetails(jewelId);
                SetButtonVisibility();
            }
        }

        private void LoadDetails(int id)
        {
            MsJewel jewel = handler.GetJewelById(id);

            if (jewel == null)
            {
                ErrorLbl.Text = "Jewel not found.";
                return;
            }

            dvJewel.DataSource = new MsJewel[] { jewel };
            dvJewel.DataBind();
        }

        private void SetButtonVisibility()
        {
            var user = Session["user"] as MsUser;
            if (user == null) return;

            if (user.UserRole == "Customer")
            {
                btnAddToCart.Visible = true;
            }
            else if (user.UserRole == "Admin")
            {
                btnEdit.Visible = true;
                btnDelete.Visible = true;
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            var user = Session["user"] as MsUser;
            if (user == null) return;

            int jewelId = 0;
            if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out jewelId))
            {
                ErrorLbl.Text = "Invalid or missing jewel ID.";
                return;
            }

            string message = cartController.AddItem(user.UserId, jewelId);

            if (message.StartsWith("Success"))
            {
                Response.Redirect("Cart.aspx");
            }
            else
            {
                ErrorLbl.Text = message.Replace("Error:", "").Trim();
            }
        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("UpdateJewelPage.aspx?id=" + Request.QueryString["id"]);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            handler.DeleteJewel(int.Parse(Request.QueryString["id"]));
            Response.Redirect("HomePage.aspx");
        }
    }
}