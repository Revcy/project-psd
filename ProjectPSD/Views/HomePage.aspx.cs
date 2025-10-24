using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectPSD.Handler;
using ProjectPSD.Models;

namespace ProjectPSD.Views
{
    public partial class HomePage : System.Web.UI.Page
    {
        private JewelHandler handler = new JewelHandler();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null && Request.Cookies["user_cookie"] != null)
            {
                int userId = Convert.ToInt32(Request.Cookies["user_cookie"].Value);
                MsUser user = new UserHandler().FetchUser(userId);

                if (user != null)
                {
                    Session["user"] = user;
                    Session["Username"] = user.UserName;
                    Session["UserID"] = user.UserId;
                    Session["role"] = user.UserRole;
                }
            }

            if (!IsPostBack)
            {
                BindJewelGrid();
            }
        }

        private void BindJewelGrid()
        {
            var jewelList = handler.GetAllJewels();
            gvHome.DataSource = jewelList;
            gvHome.DataBind();
        }

        protected void gvHome_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "detail")
            {
                int jewelId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("DetailsPage.aspx?id=" + jewelId);
            }
        }
    }
}