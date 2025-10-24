using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class Register : System.Web.UI.Page
    {
        private RegisterController controller = new RegisterController();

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

        protected void btnRegister_Click(object sender, EventArgs e)
        {
                

                string username = txtUsername.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();
                string gender = rblGender.SelectedValue;
                string dob = txtDOB.Text.Trim();

                string message = controller.Register(username, email, password, confirmPassword, gender, dob);

                if (message.StartsWith("Success:"))
                {
                    Response.Redirect("Login.aspx");
                }
                else
                {
                    ErrorLbl.Text = message.Replace("Error:", "").Trim();
                }
            }

        }
    }
