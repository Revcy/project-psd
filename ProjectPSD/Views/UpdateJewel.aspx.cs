using ProjectPSD.Handler;
using ProjectPSD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.Views
{
    public partial class UpdateJewelPage : System.Web.UI.Page
    {
        private JewelHandler handler = new JewelHandler();
        private Database1Entities2 db = new Database1Entities2();
        private int jewelId;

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

                if (Request.QueryString["id"] == null || !int.TryParse(Request.QueryString["id"], out jewelId))
                {
                    ErrorLbl.Text = "Invalid jewel ID.";
                    return;
                }

                LoadDropdowns();
                LoadJewelData(jewelId);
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

        private void LoadJewelData(int id)
        {
            MsJewel jewel = handler.GetJewelById(id);
            if (jewel == null)
            {
                ErrorLbl.Text = "Jewel not found.";
                return;
            }

            txtName.Text = jewel.JewelName;
            txtPrice.Text = jewel.JewelPrice.ToString();
            txtYear.Text = jewel.JewelReleaseYear.ToString();
            ddlCategory.SelectedValue = jewel.CategoryID.ToString();
            ddlBrand.SelectedValue = jewel.BrandId.ToString();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(Request.QueryString["id"]);
            string name = txtName.Text.Trim();
            int categoryId = int.Parse(ddlCategory.SelectedValue);
            int brandId = int.Parse(ddlBrand.SelectedValue);
            int price;
            int year;

            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtYear.Text, out year))
            {
                ErrorLbl.Text = "Price and year must be valid numbers.";
                return;
            }

            string result = handler.UpdateJewel(id, name, categoryId, brandId, price, year);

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