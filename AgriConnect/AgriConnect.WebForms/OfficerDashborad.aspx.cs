using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class OfficerDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        private class SupplyRequestApiItem
        {
            public int RequestID { get; set; }
            public int SupplierRequestID { get; set; }
            public string FarmerNIC { get; set; }
            public string NIC { get; set; }
            public string ItemName { get; set; }
            public string Item { get; set; }
            public string Quantity { get; set; }
            public string Location { get; set; }
            public string RequestDate { get; set; }
            public string Status { get; set; }
            public string RequestStatus { get; set; }
        }

        private class QuotationApiItem
        {
            public int QuotationID { get; set; }
            public string SupplierName { get; set; }
            public string SupplierNIC { get; set; }
            public string Item { get; set; }
            public string ItemName { get; set; }
            public string QuotedPrice { get; set; }
            public decimal Price { get; set; }
            public string DeliveryDate { get; set; }
            public string Status { get; set; }
        }

        private DataTable SupplyRequestsTable
        {
            get { return ViewState["SupplyRequestsTable"] as DataTable; }
            set { ViewState["SupplyRequestsTable"] = value; }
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
                RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
            }
        }

        private string GetConnectionString()
        {
            var conn = ConfigurationManager.ConnectionStrings["AgriConnectDB"]
                ?? ConfigurationManager.ConnectionStrings["Farmer_DBConnection"]
                ?? ConfigurationManager.ConnectionStrings["DefaultConnection"];

            return conn != null ? conn.ConnectionString : string.Empty;
        }

        private async Task LoadDashboardDataAsync()
        {
            await LoadSupplyRequestsAsync();
            await LoadQuotationsAsync();
            BindGrids();
        }

        private async Task LoadSupplyRequestsAsync()
        {
            DataTable dt = CreateSupplyRequestsSchema();

            // 1) Try SupplierRequest API endpoints first
            string[] apiUrls = new string[]
            {
                "https://localhost:7032/api/Supplier/GetAllSupplierRequests",
                "https://localhost:7032/api/SupplierRequest/GetAll",
                "https://localhost:7184/api/Farmer/GetAllSupplyRequests"
            };

            foreach (string url in apiUrls)
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var items = JsonConvert.DeserializeObject<List<SupplyRequestApiItem>>(json);
                        if (items != null && items.Count > 0)
                        {
                            foreach (var r in items)
                            {
                                int id = r.RequestID > 0 ? r.RequestID : r.SupplierRequestID;
                                string nic = !string.IsNullOrWhiteSpace(r.FarmerNIC) ? r.FarmerNIC : (r.NIC ?? "");
                                string item = !string.IsNullOrWhiteSpace(r.ItemName) ? r.ItemName : (r.Item ?? "");
                                string status = !string.IsNullOrWhiteSpace(r.Status)
                                    ? r.Status
                                    : (!string.IsNullOrWhiteSpace(r.RequestStatus) ? r.RequestStatus : "Pending");

                                dt.Rows.Add(
                                    id > 0 ? id.ToString() : "",
                                    nic,
                                    item,
                                    r.Quantity ?? "",
                                    r.Location ?? "",
                                    FormatDateString(r.RequestDate),
                                    status
                                );
                            }

                            SupplyRequestsTable = dt;
                            return;
                        }
                    }
                }
                catch
                {
                    // Try next API or fall back to SQL database
                }
            }

            // 2) Fallback: load directly from SupplierRequest / SupplyRequests table in SQL DB
            LoadSupplyRequestsFromDb(dt);
            SupplyRequestsTable = dt;
        }

        private void LoadSupplyRequestsFromDb(DataTable dt)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr))
                return;

            string[] queries = new string[]
            {
                "SELECT * FROM SupplierRequest ORDER BY 1 DESC",
                "SELECT * FROM SupplierRequests ORDER BY 1 DESC",
                "SELECT * FROM SupplyRequests ORDER BY 1 DESC"
            };

            foreach (string query in queries)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string idVal = GetColumnValue(reader, "RequestID", "SupplierRequestID", "Id");
                                string nicVal = GetColumnValue(reader, "FarmerNIC", "NIC");
                                string itemVal = GetColumnValue(reader, "ItemName", "Item", "CropName", "SupplyItem");
                                string qtyVal = GetColumnValue(reader, "Quantity", "Qty");
                                string locVal = GetColumnValue(reader, "Location", "Address");
                                string dateVal = FormatDateString(GetColumnValue(reader, "RequestDate", "CreatedDate", "Date"));
                                string statusVal = GetColumnValue(reader, "Status", "RequestStatus");

                                dt.Rows.Add(
                                    idVal,
                                    nicVal,
                                    itemVal,
                                    qtyVal,
                                    locVal,
                                    dateVal,
                                    string.IsNullOrWhiteSpace(statusVal) ? "Pending" : statusVal
                                );
                            }
                            return;
                        }
                    }
                }
                catch
                {
                    // Try next table name variation
                }
            }
        }

        private async Task LoadQuotationsAsync()
        {
            DataTable dt = CreateQuotationsSchema();

            // 1) Try Quotation API endpoints first
            string[] apiUrls = new string[]
            {
                "https://localhost:7032/api/Supplier/GetAllQuotations",
                "https://localhost:7032/api/Quotation/GetAllQuotations",
                "https://localhost:7227/api/Officer/GetAllQuotations"
            };

            foreach (string url in apiUrls)
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var items = JsonConvert.DeserializeObject<List<QuotationApiItem>>(json);
                        if (items != null && items.Count > 0)
                        {
                            foreach (var q in items)
                            {
                                string supplier = !string.IsNullOrWhiteSpace(q.SupplierName) ? q.SupplierName : (q.SupplierNIC ?? "");
                                string item = !string.IsNullOrWhiteSpace(q.Item) ? q.Item : (q.ItemName ?? "");
                                string price = !string.IsNullOrWhiteSpace(q.QuotedPrice)
                                    ? q.QuotedPrice
                                    : (q.Price > 0 ? q.Price.ToString("N2") : "0.00");

                                dt.Rows.Add(
                                    q.QuotationID.ToString(),
                                    supplier,
                                    item,
                                    price,
                                    FormatDateString(q.DeliveryDate),
                                    string.IsNullOrWhiteSpace(q.Status) ? "Pending" : q.Status
                                );
                            }

                            QuotationsTable = dt;
                            return;
                        }
                    }
                }
                catch
                {
                    // Try next API or fall back to SQL database
                }
            }

            // 2) Fallback: load directly from Quotations table in SQL DB
            LoadQuotationsFromDb(dt);
            QuotationsTable = dt;
        }

        private void LoadQuotationsFromDb(DataTable dt)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr))
                return;

            string[] queries = new string[]
            {
                "SELECT * FROM Quotations ORDER BY 1 DESC",
                "SELECT * FROM Quotation ORDER BY 1 DESC"
            };

            foreach (string query in queries)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string idVal = GetColumnValue(reader, "QuotationID", "Id");
                                string supplierVal = GetColumnValue(reader, "SupplierName", "Supplier", "SupplierNIC");
                                string itemVal = GetColumnValue(reader, "Item", "ItemName", "Product");
                                string priceVal = GetColumnValue(reader, "QuotedPrice", "Price", "Amount", "TotalPrice");
                                string dateVal = FormatDateString(GetColumnValue(reader, "DeliveryDate", "QuotationDate", "CreatedDate"));
                                string statusVal = GetColumnValue(reader, "Status", "QuotationStatus");

                                dt.Rows.Add(
                                    idVal,
                                    supplierVal,
                                    itemVal,
                                    priceVal,
                                    dateVal,
                                    string.IsNullOrWhiteSpace(statusVal) ? "Pending" : statusVal
                                );
                            }
                            return;
                        }
                    }
                }
                catch
                {
                    // Try next table name variation
                }
            }
        }

        private bool UpdateSupplyRequestStatusInDb(string requestId, string newStatus)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(requestId))
                return false;

            string[] queries = new string[]
            {
                "UPDATE SupplierRequest SET Status = @Status WHERE RequestID = @ID",
                "UPDATE SupplierRequest SET RequestStatus = @Status WHERE RequestID = @ID",
                "UPDATE SupplierRequest SET Status = @Status WHERE SupplierRequestID = @ID",
                "UPDATE SupplierRequests SET Status = @Status WHERE RequestID = @ID",
                "UPDATE SupplyRequests SET Status = @Status WHERE RequestID = @ID"
            };

            foreach (string query in queries)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@ID", requestId);
                        conn.Open();
                        int affected = cmd.ExecuteNonQuery();
                        if (affected > 0)
                            return true;
                    }
                }
                catch
                {
                    // Try next variation
                }
            }

            return false;
        }

        private bool UpdateQuotationStatusInDb(string quotationId, string newStatus)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(quotationId))
                return false;

            string[] queries = new string[]
            {
                "UPDATE Quotations SET Status = @Status WHERE QuotationID = @ID",
                "UPDATE Quotations SET QuotationStatus = @Status WHERE QuotationID = @ID",
                "UPDATE Quotation SET Status = @Status WHERE QuotationID = @ID"
            };

            foreach (string query in queries)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@ID", quotationId);
                        conn.Open();
                        int affected = cmd.ExecuteNonQuery();
                        if (affected > 0)
                            return true;
                    }
                }
                catch
                {
                    // Try next variation
                }
            }

            return false;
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

        private string FormatDateString(string rawDate)
        {
            if (string.IsNullOrWhiteSpace(rawDate))
                return "";

            DateTime parsed;
            if (DateTime.TryParse(rawDate, out parsed))
                return parsed.ToString("yyyy-MM-dd");

            return rawDate;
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
            gvSuppliers.DataSource = SupplyRequestsTable;
            gvSuppliers.DataBind();

            gvQuotations.DataSource = QuotationsTable;
            gvQuotations.DataBind();
        }

        protected void gvSuppliers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string targetId = e.CommandArgument.ToString();
            DataTable dt = SupplyRequestsTable;
            if (dt == null) return;

            string newStatus = e.CommandName == "ApproveSupplier" ? "Approved" :
                               e.CommandName == "DeclineSupplier" ? "Declined" : null;
            if (newStatus == null) return;

            bool dbUpdated = UpdateSupplyRequestStatusInDb(targetId, newStatus);

            foreach (DataRow row in dt.Rows)
            {
                if (row["RequestID"].ToString() == targetId)
                {
                    row["Status"] = newStatus;
                    break;
                }
            }

            ShowStatus(
                dbUpdated
                    ? "Supply Request " + targetId + " has been " + newStatus + " (saved to database)."
                    : "Supply Request " + targetId + " marked as " + newStatus + ".",
                newStatus == "Declined"
            );

            SupplyRequestsTable = dt;
            BindGrids();
        }

        protected void gvQuotations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string quotationId = e.CommandArgument.ToString();
            DataTable dt = QuotationsTable;
            if (dt == null) return;

            string newStatus = e.CommandName == "ApproveQuotation" ? "Approved" :
                               e.CommandName == "DeclineQuotation" ? "Declined" : null;
            if (newStatus == null) return;

            bool dbUpdated = UpdateQuotationStatusInDb(quotationId, newStatus);

            foreach (DataRow row in dt.Rows)
            {
                if (row["QuotationID"].ToString() == quotationId)
                {
                    row["Status"] = newStatus;
                    break;
                }
            }

            ShowStatus(
                dbUpdated
                    ? "Quotation " + quotationId + " has been " + newStatus + " (saved to database)."
                    : "Quotation " + quotationId + " marked as " + newStatus + ".",
                newStatus == "Declined"
            );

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

        private DataTable CreateSupplyRequestsSchema()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RequestID");
            dt.Columns.Add("NIC");
            dt.Columns.Add("ItemName");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Location");
            dt.Columns.Add("RequestDate");
            dt.Columns.Add("Status");
            return dt;
        }

        private DataTable CreateQuotationsSchema()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("QuotationID");
            dt.Columns.Add("SupplierName");
            dt.Columns.Add("Item");
            dt.Columns.Add("QuotedPrice");
            dt.Columns.Add("DeliveryDate");
            dt.Columns.Add("Status");
            return dt;
        }
    }
}