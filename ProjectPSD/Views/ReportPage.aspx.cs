using CrystalDecisions.CrystalReports.Engine;
using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProjectPSD.Models;

namespace ProjectPSD.Views
{
    public partial class ReportPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = Session["user"] as MsUser;
            if (user == null || user.UserRole != "Admin")
            {
                Response.Redirect("HomePage.aspx");
                return;
            }

            if (!IsPostBack)
            {
                var controller = new TransactionController();
                var dataset = controller.GetCrystalReportData();

                var report = new ReportDocument();
                report.Load(Server.MapPath("~/Report/TransactionReport.rpt"));
                report.SetDataSource(dataset);
                CrystalReportViewer1.ReportSource = report;
            }
        }
    }
}