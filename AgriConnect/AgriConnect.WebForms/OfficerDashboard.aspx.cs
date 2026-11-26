using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class OfficerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SavedEmail"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblOfficerEmail.Text = Session["SavedEmail"].ToString();
                BindOfficerGrids();
            }
        }

        protected void btnApproveAllRequests_Click(object sender, EventArgs e)
        {
            if (Session["FarmerRequests"] != null)
            {
                DataTable dt = (DataTable)Session["FarmerRequests"];
                foreach (DataRow row in dt.Rows)
                {
                    row["Status"] = "Approved by Officer";
                }
                Session["FarmerRequests"] = dt;
                lblOfficerMessage.Text = "All pending requests have been approved!";
                BindOfficerGrids();
            }
        }

        private void BindOfficerGrids()
        {
            if (Session["FarmerRequests"] != null)
            {
                gvOfficerRequests.DataSource = (DataTable)Session["FarmerRequests"];
                gvOfficerRequests.DataBind();
            }

            if (Session["SupplierQuotations"] != null)
            {
                gvOfficerQuotations.DataSource = (DataTable)Session["SupplierQuotations"];
                gvOfficerQuotations.DataBind();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}