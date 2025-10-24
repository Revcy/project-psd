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
    public partial class Login : Page
    {
        private readonly LoginController controller = new LoginController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["user"] != null || Request.Cookies["user_cookie"] != null)
                {
                    Response.Redirect("HomePage.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            bool remember = chkRememberMe.Checked;

            var result = controller.Login(username, password, remember, out MsUser loggedInUser);

            if (result.StartsWith("Success:"))
            {
                Session["user"] = loggedInUser;
                Session["UserID"] = loggedInUser.UserId;
                Session["Username"] = loggedInUser.UserName;
                Session["role"] = loggedInUser.UserRole;

                if (remember)
                {
                    HttpCookie cookie = new HttpCookie("user_cookie");
                    cookie.Value = loggedInUser.UserId.ToString();
                    cookie.Expires = DateTime.Now.AddDays(5);
                    Response.Cookies.Add(cookie);
                }

                Response.Redirect("HomePage.aspx");
            }
            else
            {
                ErrorLbl.Text = result.Replace("Error:", "").Trim();
            }
        }
    }
}