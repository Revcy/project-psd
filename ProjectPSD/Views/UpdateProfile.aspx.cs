using ProjectPSD.Controller;
using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        private ProfileController controller = new ProfileController();
        private MsUser user;

        protected void Page_Load(object sender, EventArgs e)
        {
            user = Session["user"] as MsUser;
            if (user == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            lblUsername.Text = user.UserName;
            lblEmail.Text = user.UserEmail;
            lblGender.Text = user.UserGender;
            lblDOB.Text = user.UserDOB.ToString("yyyy-MM-dd");
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPw = txtOldPassword.Text.Trim();
            string newPw = txtNewPassword.Text.Trim();
            string confirmPw = txtConfirmPassword.Text.Trim();
            string dobStr = user.UserDOB.ToString("yyyy-MM-dd");

            string result = controller.UpdateProfile(
                user.UserId,
                user.UserName,
                user.UserEmail,
                user.UserGender,
                oldPw,
                newPw,
                confirmPw,
                dobStr
            );

            if (result.StartsWith("Success"))
            {
                MsUser updatedUser = controller.GetUserById(user.UserId);
                Session["user"] = updatedUser;

                ErrorLbl.ForeColor = System.Drawing.Color.Green;
                ErrorLbl.Text = result.Replace("Success:", "").Trim();
            }
            else
            {
                ErrorLbl.ForeColor = System.Drawing.Color.Red;
                ErrorLbl.Text = result.Replace("Error:", "").Trim();
            }
        }
    }
}