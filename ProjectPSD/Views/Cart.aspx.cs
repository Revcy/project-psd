using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectPSD.Controller;
using ProjectPSD.Models;

namespace ProjectPSD.Views
{
    public partial class CartPage : System.Web.UI.Page
    {
        private CartController cartController = new CartController();
        private TransactionController transactionController = new TransactionController();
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
                LoadCart();
            }
        }

        private void LoadCart()
        {
            var rawCartItems = cartController.GetCart(user.UserId);

            var cartItems = rawCartItems.Select(c => new
            {
                c.JewelID,
                JewelName = c.MsJewel.JewelName,
                BrandName = c.MsJewel.MsBrand.BrandName,
                Price = c.MsJewel.JewelPrice,
                Quantity = c.Quantity,
                Subtotal = c.Quantity * c.MsJewel.JewelPrice
            }).ToList();

            gvCart.DataSource = cartItems;
            gvCart.DataBind();

            decimal total = cartItems.Sum(c => c.Subtotal);
            lblTotal.Text = $"Rp{total:0.00}";
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int jewelId = Convert.ToInt32(e.CommandArgument);
            var row = ((GridViewRow)((Control)e.CommandSource).NamingContainer);
            var txtQty = (TextBox)row.FindControl("txtQty");

            if (e.CommandName == "UpdateItem")
            {
                if (int.TryParse(txtQty.Text.Trim(), out int newQty) && newQty > 0)
                {
                    var result = cartController.UpdateItem(user.UserId, jewelId, newQty);
                    if (result.StartsWith("Error"))
                        ErrorLbl.Text = result.Replace("Error:", "").Trim();
                }
                else
                {
                    ErrorLbl.Text = "Quantity must be a number greater than 0.";
                }
            }
            else if (e.CommandName == "RemoveItem")
            {
                var result = cartController.RemoveItem(user.UserId, jewelId);
                if (result.StartsWith("Error"))
                    ErrorLbl.Text = result.Replace("Error:", "").Trim();
            }

            LoadCart();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            cartController.Clear(user.UserId);
            LoadCart();
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (ddlPaymentMethod.SelectedValue == "")
            {
                ErrorLbl.Text = "Please select a payment method.";
                return;
            }

            var cartItems = cartController.GetCart(user.UserId);
            if (!cartItems.Any())
            {
                ErrorLbl.Text = "Your cart is empty.";
                return;
            }

            string result = transactionController.CreateTransaction(user.UserId, ddlPaymentMethod.SelectedValue, cartItems);

            if (result.StartsWith("Success"))
            {
                Response.Redirect("MyOrder.aspx");
            }
            else
            {
                ErrorLbl.Text = result.Replace("Error:", "").Trim();
            }
        }
    }
}