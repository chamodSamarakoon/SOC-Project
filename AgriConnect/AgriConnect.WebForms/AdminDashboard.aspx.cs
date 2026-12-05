using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
                ShowSection("Dashboard");
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Admin";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadDashboard()
        {
            lblTotalFarmers.Text = GetSampleFarmers().Rows.Count.ToString();
            lblTotalBuyers.Text = GetSampleOrders().Rows.Count.ToString();
            lblTotalSuppliers.Text = GetSampleSuppliers().Rows.Count.ToString();
            lblTotalOfficers.Text = GetSampleOfficers().Rows.Count.ToString();
        }

        protected void Navigate_Click(object sender, EventArgs e)
        {
            LinkButton linkBtn = sender as LinkButton;
            Button normalBtn = sender as Button;

            string targetSection = linkBtn != null
                ? linkBtn.CommandArgument
                : (normalBtn != null ? normalBtn.CommandArgument : "Dashboard");

            ShowSection(targetSection);
        }

        private void ShowSection(string section)
        {
            SetActiveMenu(section);

            if (string.Equals(section, "Dashboard", StringComparison.OrdinalIgnoreCase))
            {
                pnlDashboardHome.Visible = true;
                pnlSectionDetail.Visible = false;
                return;
            }

            pnlDashboardHome.Visible = false;
            pnlSectionDetail.Visible = true;

            switch (section)
            {
                case "Farmers":
                    lblSectionTitle.Text = "👨‍🌾 Registered Farmers";
                    gvSectionData.DataSource = GetSampleFarmers();
                    break;

                case "Buyers":
                    lblSectionTitle.Text = "🛒 Registered Buyers";
                    gvSectionData.DataSource = GetSampleBuyers();
                    break;

                case "Suppliers":
                    lblSectionTitle.Text = "🚜 Registered Suppliers";
                    gvSectionData.DataSource = GetSampleSuppliers();
                    break;

                case "Officers":
                    lblSectionTitle.Text = "👨‍💼 Registered Officers";
                    gvSectionData.DataSource = GetSampleOfficers();
                    break;

                case "Orders":
                    lblSectionTitle.Text = "📦 System Orders";
                    gvSectionData.DataSource = GetSampleOrders();
                    break;

                case "Quotations":
                    lblSectionTitle.Text = "📋 Supplier Quotations";
                    gvSectionData.DataSource = GetSampleQuotations();
                    break;

                case "Requests":
                    lblSectionTitle.Text = "📨 Supply Requests";
                    gvSectionData.DataSource = GetSampleRequests();
                    break;

                default:
                    lblSectionTitle.Text = "Dashboard Overview";
                    pnlDashboardHome.Visible = true;
                    pnlSectionDetail.Visible = false;
                    return;
            }

            gvSectionData.DataBind();
        }

        private void SetActiveMenu(string activeSection)
        {
            lnkDashboard.CssClass = "nav-link";
            lnkFarmers.CssClass = "nav-link";
            lnkBuyers.CssClass = "nav-link";
            lnkSuppliers.CssClass = "nav-link";
            lnkOfficers.CssClass = "nav-link";
            lnkOrders.CssClass = "nav-link";
            lnkQuotations.CssClass = "nav-link";
            lnkRequests.CssClass = "nav-link";

            switch (activeSection)
            {
                case "Dashboard":
                    lnkDashboard.CssClass = "nav-link active";
                    break;
                case "Farmers":
                    lnkFarmers.CssClass = "nav-link active";
                    break;
                case "Buyers":
                    lnkBuyers.CssClass = "nav-link active";
                    break;
                case "Suppliers":
                    lnkSuppliers.CssClass = "nav-link active";
                    break;
                case "Officers":
                    lnkOfficers.CssClass = "nav-link active";
                    break;
                case "Orders":
                    lnkOrders.CssClass = "nav-link active";
                    break;
                case "Quotations":
                    lnkQuotations.CssClass = "nav-link active";
                    break;
                case "Requests":
                    lnkRequests.CssClass = "nav-link active";
                    break;
            }
        }

        private DataTable GetSampleFarmers()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Name");
            dt.Columns.Add("Phone");
            dt.Rows.Add("1", "981234567V", "Nethmini Senarathna", "0766737857");
            dt.Rows.Add("2", "200012345678", "Kamal Perera", "0712345678");
            return dt;
        }

        private DataTable GetSampleBuyers()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Buyer Name");
            dt.Columns.Add("Contact");
            dt.Rows.Add("1", "FreshMart Wholesale", "0771122334");
            return dt;
        }

        private DataTable GetSampleSuppliers()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Supplier Name");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Phone");
            dt.Rows.Add("1", "GreenSeed Supplies", "954567890V", "0759988776");
            return dt;
        }

        private DataTable GetSampleOfficers()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Officer Name");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Phone");
            dt.Rows.Add("1", "Sunil Rathnayake", "887654321V", "0705544332");
            return dt;
        }

        private DataTable GetSampleOrders()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Order ID");
            dt.Columns.Add("Item");
            dt.Columns.Add("Status");
            dt.Rows.Add("ORD-101", "Paddy (500 kg)", "Pending");
            return dt;
        }

        private DataTable GetSampleQuotations()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Quotation ID");
            dt.Columns.Add("Supplier");
            dt.Columns.Add("Amount (LKR)");
            dt.Rows.Add("QT-201", "GreenSeed Supplies", "125,000");
            return dt;
        }

        private DataTable GetSampleRequests()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Request ID");
            dt.Columns.Add("Requested By");
            dt.Columns.Add("Details");
            dt.Rows.Add("REQ-301", "Nethmini Senarathna", "Fertilizer Request");
            return dt;
        }
    }
}