using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
            public int SupplierID { get; set; }
            public string SupplierNIC { get; set; }
            public string NIC { get; set; }
            public string SupplierName { get; set; }
            public string Quation { get; set; }
            public string SupplierQuation { get; set; }
            public string Location { get; set; }
            public string SupplierLocation { get; set; }
            public string SupplierPhoneNo { get; set; }
            public string RequestDate { get; set; }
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

            try
            {
                // 1) Try loading real data from Supplier API
                HttpResponseMessage response = await client.GetAsync("https://localhost:7032/api/Supplier/GetAllSuppliers");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var suppliers = JsonConvert.DeserializeObject<List<SupplierApiItem>>(json);

                    if (suppliers != null)
                    {
                        foreach (var s in suppliers)
                        {
                            string idValue = s.RequestID > 0
                                ? s.RequestID.ToString()
                                : (s.SupplierID > 0 ? s.SupplierID.ToString() : "");

                            string nic = !string.IsNullOrWhiteSpace(s.SupplierNIC) ? s.SupplierNIC : (s.NIC ?? "");
                            string quationText = !string.IsNullOrWhiteSpace(s.Quation)
                                ? s.Quation
                                : (s.SupplierQuation ?? "");
                            string locationText = !string.IsNullOrWhiteSpace(s.Location)
                                ? s.Location
                                : (!string.IsNullOrWhiteSpace(s.SupplierLocation) ? s.SupplierLocation : (s.SupplierPhoneNo ?? ""));
                            string reqDate = !string.IsNullOrWhiteSpace(s.RequestDate)
                                ? s.RequestDate
                                : (!string.IsNullOrWhiteSpace(s.SupplierRequestDate) ? s.SupplierRequestDate : "");
                            string status = string.IsNullOrWhiteSpace(s.Status) ? "Pending" : s.Status;

                            dt.Rows.Add(
                                idValue,
                                idValue,
                                nic,
                                s.SupplierName ?? "",
                                quationText,
                                quationText,
                                locationText,
                                s.SupplierPhoneNo ?? locationText,
                                reqDate,
                                status
                            );
                        }
                    }

                    SuppliersTable = dt;
                    BindGrids();
                    return;
                }
            }
            catch
            {
                // API unreachable -> fallback to direct Farmer_DB query if configured
            }

            // 2) Fallback: load directly from Farmer_DB if connection string exists
            LoadFromDatabaseIfAvailable(dt);
            SuppliersTable = dt;
            BindGrids();
        }

        private void LoadFromDatabaseIfAvailable(DataTable dt)
        {
            try
            {
                var connStringSettings = ConfigurationManager.ConnectionStrings["Farmer_DBConnection"]
                    ?? ConfigurationManager.ConnectionStrings["DefaultConnection"];

                if (connStringSettings == null || string.IsNullOrWhiteSpace(connStringSettings.ConnectionString))
                    return;

                using (SqlConnection conn = new SqlConnection(connStringSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Suppliers", conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string idVal = GetColumnValue(reader, "RequestID", "SupplierID", "Id");
                            string nicVal = GetColumnValue(reader, "SupplierNIC", "NIC");
                            string nameVal = GetColumnValue(reader, "SupplierName", "Name");
                            string quatVal = GetColumnValue(reader, "Quation", "SupplierQuation", "Category");
                            string locVal = GetColumnValue(reader, "Location", "SupplierLocation", "Address");
                            string dateVal = GetColumnValue(reader, "RequestDate", "SupplierRequestDate", "CreatedDate");
                            string statusVal = GetColumnValue(reader, "Status");

                            dt.Rows.Add(
                                idVal,
                                idVal,
                                nicVal,
                                nameVal,
                                quatVal,
                                quatVal,
                                locVal,
                                locVal,
                                string.IsNullOrWhiteSpace(dateVal) ? "" : dateVal,
                                string.IsNullOrWhiteSpace(statusVal) ? "Pending" : statusVal
                            );
                        }
                    }
                }
            }
            catch
            {
                // Leave table empty rather than showing fake rows
            }
        }

        private string GetColumnValue(SqlDataReader reader, params string[] candidates)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string colName = reader.GetName(i);
                foreach (var c in candidates)
                {
                    if (string.Equals(colName, c, StringComparison.OrdinalIgnoreCase))
                    {
                        return reader.IsDBNull(i) ? "" : reader.GetValue(i).ToString();
                    }
                }
            }
            return "";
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
            string targetId = e.CommandArgument.ToString();
            DataTable dt = SuppliersTable;
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                if (row["RequestID"].ToString() == targetId || row["SupplierID"].ToString() == targetId)
                {
                    if (e.CommandName == "ApproveSupplier")
                    {
                        row["Status"] = "Approved";
                        ShowStatus("Supplier " + targetId + " has been Approved.", false);
                    }
                    else if (e.CommandName == "DeclineSupplier")
                    {
                        row["Status"] = "Declined";
                        ShowStatus("Supplier " + targetId + " has been Declined.", true);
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
            dt.Columns.Add("RequestID");
            dt.Columns.Add("SupplierID");
            dt.Columns.Add("NIC");
            dt.Columns.Add("SupplierName");
            dt.Columns.Add("Quation");
            dt.Columns.Add("Category");
            dt.Columns.Add("Location");
            dt.Columns.Add("PhoneNo");
            dt.Columns.Add("RequestDate");
            dt.Columns.Add("Status");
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