using ProjectPSD.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectPSD.Models;

namespace ProjectPSD.Views
{
    public partial class AddJewelPage : System.Web.UI.Page
    {
        private JewelHandler handler = new JewelHandler();
        private Database1Entities2 db = new Database1Entities2();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var user = Session["user"] as MsUser;
                if (user == null || user.UserRole != "Admin")
                {
                    Response.Redirect("HomePage.aspx");
                    return;
                }

                LoadDropdowns();
            }
        }

        private void LoadDropdowns()
        {
            ddlCategory.DataSource = db.MsCategories.ToList();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryID";
            ddlCategory.DataBind();

            ddlBrand.DataSource = db.MsBrands.ToList();
            ddlBrand.DataTextField = "BrandName";
            ddlBrand.DataValueField = "BrandID";
            ddlBrand.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int categoryId = int.Parse(ddlCategory.SelectedValue);
            int brandId = int.Parse(ddlBrand.SelectedValue);
            int price;
            int year;

            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtYear.Text, out year))
            {
                ErrorLbl.Text = "Price and Year must be valid numbers.";
                return;
            }

            string result = handler.InsertJewel(name, categoryId, brandId, price, year);

            if (result.StartsWith("Success:"))
            {
                Response.Redirect("HomePage.aspx");
            }
            else
            {
                ErrorLbl.Text = result.Replace("Error:", "").Trim();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomePage.aspx");
        }
    }
}