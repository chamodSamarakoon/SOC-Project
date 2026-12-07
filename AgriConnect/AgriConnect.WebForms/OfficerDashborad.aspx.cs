using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class OfficerDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        private class SupplierApiItem
        {
            public int RequestID { get; set; }
            public string SupplierNIC { get; set; }
            public string SupplierName { get; set; }
            public string SupplierQuation { get; set; }
            public string SupplierLocation { get; set; }

            public string SupplierRequestDate { get; set; }
            public string Status { get; set; }
        }

        private DataTable SuppliersTable
        {
            get { return ViewState["SuppliersTable"] as DataTable; }
            set { ViewState["SuppliersTable"] = value; }
        }

        private DataTable QuotationsTable
        {
            get { return ViewState["QuotationsTable"] as DataTable; }
            set { ViewState["QuotationsTable"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                QuotationsTable = CreateSampleQuotations();
                RegisterAsyncTask(new PageAsyncTask(LoadSuppliersAsync));
            }
        }

        private async Task LoadSuppliersAsync()
        {
            DataTable dt = CreateSuppliersSchema();
            bool loadedFromApi = false;

            try
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7032/api/Supplier/GetAllSuppliers");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var suppliers = JsonConvert.DeserializeObject<List<SupplierApiItem>>(json);

                    if (suppliers != null && suppliers.Count > 0)
                    {
                        foreach (var s in suppliers)
                        {
                            string status = string.IsNullOrWhiteSpace(s.Status) ? "Pending" : s.Status;
                            string category = string.IsNullOrWhiteSpace(s.SupplierQuation) ? "General Supply" : s.SupplierQuation;
                            dt.Rows.Add(
                                s.RequestID.ToString(),
                                s.SupplierNIC ?? "",
                                s.SupplierName ?? "",
                                category,
                                s.SupplierLocation ?? "",
                                status
                            );
                        }
                        loadedFromApi = true;
                    }
                }
            }
            catch
            {
                loadedFromApi = false;
            }

            SuppliersTable = loadedFromApi ? dt : CreateSampleSuppliers();
            BindGrids();
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Officer";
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

        private void BindGrids()
        {
            gvSuppliers.DataSource = SuppliersTable;
            gvSuppliers.DataBind();

            gvQuotations.DataSource = QuotationsTable;
            gvQuotations.DataBind();
        }

        protected void gvSuppliers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string supplierId = e.CommandArgument.ToString();
            DataTable dt = SuppliersTable;
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                if (row["SupplierID"].ToString() == supplierId)
                {
                    if (e.CommandName == "ApproveSupplier")
                    {
                        row["Status"] = "Approved";
                        ShowStatus("Supplier " + supplierId + " has been Approved.", false);
                    }
                    else if (e.CommandName == "DeclineSupplier")
                    {
                        row["Status"] = "Declined";
                        ShowStatus("Supplier " + supplierId + " has been Declined.", true);
                    }
                    break;
                }
            }

            SuppliersTable = dt;
            BindGrids();
        }

        protected void gvQuotations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string quotationId = e.CommandArgument.ToString();
            DataTable dt = QuotationsTable;
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                if (row["QuotationID"].ToString() == quotationId)
                {
                    if (e.CommandName == "ApproveQuotation")
                    {
                        row["Status"] = "Approved";
                        ShowStatus("Quotation " + quotationId + " has been Approved.", false);
                    }
                    else if (e.CommandName == "DeclineQuotation")
                    {
                        row["Status"] = "Declined";
                        ShowStatus("Quotation " + quotationId + " has been Declined.", true);
                    }
                    break;
                }
            }

            QuotationsTable = dt;
            BindGrids();
        }

        private void ShowStatus(string message, bool isDeclined)
        {
            lblStatusMessage.ForeColor = isDeclined
                ? System.Drawing.Color.Red
                : System.Drawing.Color.Green;
            lblStatusMessage.Text = message;
        }

        private DataTable CreateSuppliersSchema()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SupplierID");
            dt.Columns.Add("NIC");
            dt.Columns.Add("SupplierName");
            dt.Columns.Add("Category");
            dt.Columns.Add("PhoneNo");
            dt.Columns.Add("Status");
            return dt;
        }

        private DataTable CreateSampleSuppliers()
        {
            DataTable dt = CreateSuppliersSchema();
            dt.Rows.Add("301", "954567890V", "GreenSeed Supplies", "Fertilizer & Seeds", "0759988776", "Pending");
            dt.Rows.Add("302", "921122334V", "Lanka Agro Traders", "Crop Protection", "0774455667", "Pending");
            return dt;
        }

        private DataTable CreateSampleQuotations()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("QuotationID");
            dt.Columns.Add("SupplierName");
            dt.Columns.Add("Item");
            dt.Columns.Add("QuotedPrice");
            dt.Columns.Add("DeliveryDate");
            dt.Columns.Add("Status");

            dt.Rows.Add("QT-201", "GreenSeed Supplies", "Urea Fertilizer (500 kg)", "125,000", "2026-12-15", "Pending");
            dt.Rows.Add("QT-202", "Lanka Agro Traders", "Hybrid Paddy Seeds (200 kg)", "68,000", "2026-12-18", "Pending");
            return dt;
        }
    }
}