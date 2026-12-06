using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class FarmerDashbord : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SavedNIC"] == null || string.IsNullOrWhiteSpace(Session["SavedNIC"].ToString()))
            {
                Session["SavedNIC"] = "200012345678";
            }

            if (Session["SavedRole"] == null || string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
            {
                Session["SavedRole"] = "Farmer";
            }

            if (!IsPostBack)
            {
                lblFarmerEmail.Text = Session["SavedNIC"].ToString();
                BindRequestsGrid();
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Farmer";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            string item = txtItemName.Text.Trim();
            string qty = txtQuantity.Text.Trim();
            string notes = txtNotes.Text.Trim();

            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(qty))
            {
                lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                lblRequestStatus.Text = "Please enter item name and quantity.";
                return;
            }

            DataTable dt = GetRequestsTable();
            dt.Rows.Add(item, qty, notes, "Pending");
            Session["FarmerRequests"] = dt;

            lblRequestStatus.ForeColor = System.Drawing.Color.Green;
            lblRequestStatus.Text = "Supply request submitted!";

            txtItemName.Text = "";
            txtQuantity.Text = "";
            txtNotes.Text = "";

            BindRequestsGrid();
        }

        private DataTable GetRequestsTable()
        {
            if (Session["FarmerRequests"] != null)
                return (DataTable)Session["FarmerRequests"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Notes");
            dt.Columns.Add("Status");
            return dt;
        }

        private void BindRequestsGrid()
        {
            gvSupplyRequests.DataSource = GetRequestsTable();
            gvSupplyRequests.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}