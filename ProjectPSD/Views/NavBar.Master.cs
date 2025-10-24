using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class NavBar : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMenu();
            }
        }
        protected void NavigationMenu_MenuItemClick(object sender, MenuEventArgs e)
        {
            if (e.Item.Text == "Logout")
            {
                Session.Clear();

                if (Request.Cookies["user_cookie"] != null)
                {
                    Response.Cookies["user_cookie"].Expires = DateTime.Now.AddDays(-1);
                }

                Response.Redirect("~/Views/Login.aspx");
            }
        }


        private void LoadMenu()
        {
            NavigationMenu.Items.Clear();

            // Guest
            if (Session["role"] == null)
            {
                NavigationMenu.Items.Add(new MenuItem("Home", "", "", "~/Views/HomePage.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Login", "", "", "~/Views/Login.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Register", "", "", "~/Views/Register.aspx"));
            }
            // Customer
            else if (Session["role"].ToString() == "Customer")
            {
                NavigationMenu.Items.Add(new MenuItem("Home", "", "", "~/Views/HomePage.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Cart", "", "", "~/Views/Cart.aspx"));
                NavigationMenu.Items.Add(new MenuItem("My Orders", "", "", "~/Views/MyOrder.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Profile", "", "", "~/Views/UpdateProfile.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Logout"));

                lblUser.Text = "Welcome, " + Session["username"];
            }
            // Admin
            else if (Session["role"].ToString() == "Admin")
            {
                NavigationMenu.Items.Add(new MenuItem("Home", "", "", "~/Views/HomePage.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Add Jewel", "", "", "~/Views/AddJewel.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Handle Orders", "", "", "~/Views/HandleOrder.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Reports", "", "", "~/Views/ReportPage.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Profile", "", "", "~/Views/UpdateProfile.aspx"));
                NavigationMenu.Items.Add(new MenuItem("Logout"));

                lblUser.Text = "Welcome, Admin";
            }
        }

    }
}