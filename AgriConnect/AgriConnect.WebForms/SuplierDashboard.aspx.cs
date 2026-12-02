using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class SuplierDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["SavedNIC"] == null)
            //{
            //    Response.Redirect("Login.aspx");
            //    return;
            //}

            //if (!IsPostBack)
            //{
            //    lblSupplierEmail.Text = Session["SavedNIC"].ToString();
            //    BindGrids();
            //}
        }

        protected void btnSubmitQuote_Click(object sender, EventArgs e)
        {
            string item = txtQuoteItem.Text.Trim();
            string price = txtQuotePrice.Text.Trim();
            string deliveryDate = txtDeliveryDate.Text;

            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(price))
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter item name and price.";
                return;
            }

            DataTable dt = GetQuotationsTable();
            dt.Rows.Add(Session["SavedEmail"].ToString(), item, "LKR " + price, deliveryDate, "Submitted");
            Session["SupplierQuotations"] = dt;

            lblQuoteStatus.ForeColor = System.Drawing.Color.Green;
            lblQuoteStatus.Text = "Quotation submitted successfully!";

            txtQuoteItem.Text = "";
            txtQuotePrice.Text = "";
            txtDeliveryDate.Text = "";

            BindGrids();
        }

        private DataTable GetQuotationsTable()
        {
            if (Session["SupplierQuotations"] != null)
                return (DataTable)Session["SupplierQuotations"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Supplier");
            dt.Columns.Add("Item");
            dt.Columns.Add("Price");
            dt.Columns.Add("DeliveryDate");
            dt.Columns.Add("Status");
            return dt;
        }

        private void BindGrids()
        {
            if (Session["FarmerRequests"] != null)
            {
                gvAllRequests.DataSource = (DataTable)Session["FarmerRequests"];
                gvAllRequests.DataBind();
            }

            gvQuotations.DataSource = GetQuotationsTable();
            gvQuotations.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }

        protected void gvAllRequests_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
        

        
        

        
    
