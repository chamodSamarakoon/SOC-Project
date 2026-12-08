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
    public partial class AdminDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        private class FarmerData
        {
            public int FarmerID { get; set; }
            public string FarmerNIC { get; set; }
            public string Farmername { get; set; }
            public string FarmerPhoneNo { get; set; }
        }

        private class SupplierData
        {
            public int SupplierID { get; set; }
            public string SupplierNIC { get; set; }
            public string SupplierName { get; set; }
            public string SupplierPhoneNo { get; set; }
        }

        private class OfficerData
        {
            public int OfficerID { get; set; }
            public string OfficerNIC { get; set; }
            public string OfficerName { get; set; }
            public string OfficerPhoneNo { get; set; }
        }

        private class OrderData
        {
            public int OrderID { get; set; }
            public string ItemName { get; set; }
            public int Quantity { get; set; }
            public string Status { get; set; }
        }

        private class BuyerData
        {
            public int BuyerID { get; set; }
            public string BuyerName { get; set; }
            public string ContactNo { get; set; }
            public string Email { get; set; }
        }

        private class QuotationData
        {
            public int QuotationID { get; set; }
            public string SupplierName { get; set; }
            public string ItemName { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
        }

        private class SupplyRequestData
        {
            public int RequestID { get; set; }
            public string FarmerNIC { get; set; }
            public string ItemName { get; set; }
            public int Quantity { get; set; }
            public string Location { get; set; }
            public string RequestStatus { get; set; }
        }

        private class AuditLogData
        {
            public int LogID { get; set; }
            public string Timestamp { get; set; }
            public string TargetService { get; set; }
            public string Remarks { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadDashboardAsync));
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

        private string GetBaseUrl(string appSettingKey, string fallbackUrl)
        {
            string val = ConfigurationManager.AppSettings[appSettingKey];
            string target = string.IsNullOrWhiteSpace(val) ? fallbackUrl : val.Trim();
            return target.TrimEnd('/') + "/";
        }

        private string GetConnectionString(string name = "Admin_DB")
        {
            var setting = ConfigurationManager.ConnectionStrings[name];
            if (setting == null)
                throw new InvalidOperationException($"Connection string '{name}' was not found in Web.config.");
            return setting.ConnectionString;
        }

        private async Task LoadDashboardAsync()
        {
            DataTable farmers = await GetFarmersAsync();
            DataTable suppliers = await GetSuppliersAsync();
            DataTable officers = await GetOfficersAsync();
            DataTable orders = await GetOrdersAsync();

            lblTotalFarmers.Text = farmers.Rows.Count.ToString();
            lblTotalBuyers.Text = orders.Rows.Count.ToString();
            lblTotalSuppliers.Text = suppliers.Rows.Count.ToString();
            lblTotalOfficers.Text = officers.Rows.Count.ToString();
        }

        protected void Navigate_Click(object sender, EventArgs e)
        {
            LinkButton linkBtn = sender as LinkButton;
            Button normalBtn = sender as Button;

            string targetSection = linkBtn != null
                ? linkBtn.CommandArgument
                : (normalBtn != null ? normalBtn.CommandArgument : "Dashboard");

            RegisterAsyncTask(new PageAsyncTask(() => ShowSectionAsync(targetSection)));
        }

        private void ShowSection(string section)
        {
            SetActiveMenu(section);

            if (string.Equals(section, "Dashboard", StringComparison.OrdinalIgnoreCase))
            {
                pnlDashboardHome.Visible = true;
                pnlSectionDetail.Visible = false;
                pnlAuditLogForm.Visible = false;
            }
        }

        private async Task ShowSectionAsync(string section)
        {
            SetActiveMenu(section);
            pnlAuditLogForm.Visible = false;

            if (string.Equals(section, "Dashboard", StringComparison.OrdinalIgnoreCase))
            {
                await LoadDashboardAsync();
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
                    gvSectionData.DataSource = await GetFarmersAsync();
                    break;

                case "Buyers":
                    lblSectionTitle.Text = "🛒 Registered Buyers";
                    gvSectionData.DataSource = await GetBuyersAsync();
                    break;

                case "Suppliers":
                    lblSectionTitle.Text = "🚜 Registered Suppliers";
                    gvSectionData.DataSource = await GetSuppliersAsync();
                    break;

                case "Officers":
                    lblSectionTitle.Text = "👨‍💼 Registered Officers";
                    gvSectionData.DataSource = await GetOfficersAsync();
                    break;

                case "Orders":
                    lblSectionTitle.Text = "📦 System Orders";
                    gvSectionData.DataSource = await GetOrdersAsync();
                    break;

                case "Quotations":
                    lblSectionTitle.Text = "📋 Supplier Quotations";
                    gvSectionData.DataSource = await GetQuotationsAsync();
                    break;

                case "Requests":
                    lblSectionTitle.Text = "📨 Supply Requests";
                    gvSectionData.DataSource = await GetSupplyRequestsAsync();
                    break;

                case "AuditLog":
                    lblSectionTitle.Text = "📝 Audit Log";
                    pnlAuditLogForm.Visible = true;
                    txtAuditTimestamp.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    lblAuditStatus.Text = "";
                    gvSectionData.DataSource = await GetAuditLogsAsync();
                    break;

                default:
                    lblSectionTitle.Text = "Dashboard Overview";
                    pnlDashboardHome.Visible = true;
                    pnlSectionDetail.Visible = false;
                    return;
            }

            gvSectionData.DataBind();
        }

        protected void btnSaveAuditLog_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlTargetService.SelectedValue))
            {
                lblAuditStatus.ForeColor = System.Drawing.Color.Red;
                lblAuditStatus.Text = "Please select a Target Service.";
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(SaveAuditLogAsync));
        }

        private async Task SaveAuditLogAsync()
        {
            DateTime currentTimestamp = DateTime.Now;
            string targetService = ddlTargetService.SelectedValue;
            string remarks = txtAuditRemarks.Text.Trim();

            try
            {
                string adminApiBase = GetBaseUrl("AdminApiBaseUrl", "https://localhost:7184/");
                var payload = new
                {
                    Timestamp = currentTimestamp.ToString("o"),
                    TargetService = targetService,
                    Remarks = remarks
                };

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Update route to match your AuditLog controller endpoint
                HttpResponseMessage response = await client.PostAsync(adminApiBase + "api/AuditLog/AddAuditLog", content);
                if (response.IsSuccessStatusCode)
                {
                    txtAuditTimestamp.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    ddlTargetService.SelectedIndex = 0;
                    txtAuditRemarks.Text = "";

                    lblAuditStatus.ForeColor = System.Drawing.Color.Green;
                    lblAuditStatus.Text = "Audit log saved via API successfully!";

                    gvSectionData.DataSource = await GetAuditLogsAsync();
                    gvSectionData.DataBind();
                    return;
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                lblAuditStatus.ForeColor = System.Drawing.Color.Red;
                lblAuditStatus.Text = $"API error saving audit log ({(int)response.StatusCode}): {errorBody}";
            }
            catch (Exception ex)
            {
                lblAuditStatus.ForeColor = System.Drawing.Color.Red;
                lblAuditStatus.Text = "Error saving audit log via API: " + ex.Message;
            }
        }

        private async Task<DataTable> GetOrdersAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Order ID");
            dt.Columns.Add("Item");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Status");

            try
            {
                string farmerApiBase = GetBaseUrl("FarmerApiBaseUrl", "https://localhost:7184/");
                // Update route to match your Order controller endpoint
                HttpResponseMessage response = await client.GetAsync(farmerApiBase + "api/Order/GetOrderDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var orders = JsonConvert.DeserializeObject<List<OrderData>>(json);
                    if (orders != null)
                    {
                        foreach (var o in orders)
                        {
                            dt.Rows.Add(o.OrderID, o.ItemName, o.Quantity, o.Status);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Farmer_DB", "SELECT * FROM Orders", "Order ID", "Item", "Status");
        }

        private async Task<DataTable> GetBuyersAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Buyer Name");
            dt.Columns.Add("Contact");
            dt.Columns.Add("Email");

            try
            {
                string adminApiBase = GetBaseUrl("AdminApiBaseUrl", "https://localhost:7184/");
                // Update route to match your Buyer controller endpoint
                HttpResponseMessage response = await client.GetAsync(adminApiBase + "api/Buyer/GetBuyerDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var buyers = JsonConvert.DeserializeObject<List<BuyerData>>(json);
                    if (buyers != null)
                    {
                        foreach (var b in buyers)
                        {
                            dt.Rows.Add(b.BuyerID, b.BuyerName, b.ContactNo, b.Email);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Admin_DB", "SELECT * FROM Buyers", "ID", "Buyer Name", "Contact");
        }

        private async Task<DataTable> GetQuotationsAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Quotation ID");
            dt.Columns.Add("Supplier");
            dt.Columns.Add("Item");
            dt.Columns.Add("Amount (LKR)");
            dt.Columns.Add("Status");

            try
            {
                string supplierApiBase = GetBaseUrl("SupplierApiBaseUrl", "https://localhost:7032/");
                // Update route to match your Quotation controller endpoint
                HttpResponseMessage response = await client.GetAsync(supplierApiBase + "api/Quotation/GetQuotationDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var quotations = JsonConvert.DeserializeObject<List<QuotationData>>(json);
                    if (quotations != null)
                    {
                        foreach (var q in quotations)
                        {
                            dt.Rows.Add(q.QuotationID, q.SupplierName, q.ItemName, q.Amount, q.Status);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Supplier_DB", "SELECT * FROM Quotations", "Quotation ID", "Supplier", "Amount (LKR)");
        }

        private async Task<DataTable> GetSupplyRequestsAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Request ID");
            dt.Columns.Add("Farmer NIC");
            dt.Columns.Add("Item");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Location");
            dt.Columns.Add("Status");

            try
            {
                string farmerApiBase = GetBaseUrl("FarmerApiBaseUrl", "https://localhost:7184/");
                HttpResponseMessage response = await client.GetAsync(farmerApiBase + "api/SupplyReq/GetSupplyReqDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var requests = JsonConvert.DeserializeObject<List<SupplyRequestData>>(json);
                    if (requests != null)
                    {
                        foreach (var r in requests)
                        {
                            dt.Rows.Add(r.RequestID, r.FarmerNIC, r.ItemName, r.Quantity, r.Location, r.RequestStatus);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Admin_DB", "SELECT * FROM SupplyRequests", "Request ID", "Requested By", "Details");
        }

        private async Task<DataTable> GetAuditLogsAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Log ID");
            dt.Columns.Add("Timestamp");
            dt.Columns.Add("Target Service");
            dt.Columns.Add("Remarks");

            try
            {
                string adminApiBase = GetBaseUrl("AdminApiBaseUrl", "https://localhost:7007/");
                // Update route to match your AuditLog controller endpoint
                HttpResponseMessage response = await client.GetAsync(adminApiBase + "api/AuditLog/GetAuditLogs");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var logs = JsonConvert.DeserializeObject<List<AuditLogData>>(json);
                    if (logs != null)
                    {
                        foreach (var l in logs)
                        {
                            dt.Rows.Add(l.LogID, l.Timestamp, l.TargetService, l.Remarks);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetAuditLogsFromDatabase();
        }

        private DataTable GetAuditLogsFromDatabase()
        {
            DataTable dt = new DataTable();
            string connStr = GetConnectionString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT LogID AS [Log ID], CONVERT(VARCHAR(19), Timestamp, 120) AS [Timestamp], TargetService AS [Target Service], Remarks FROM AuditLog ORDER BY LogID DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch
            {
                dt.Columns.Add("Log ID");
                dt.Columns.Add("Timestamp");
                dt.Columns.Add("Target Service");
                dt.Columns.Add("Remarks");
            }

            return dt;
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
            lnkAuditLog.CssClass = "nav-link";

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
                case "AuditLog":
                    lnkAuditLog.CssClass = "nav-link active";
                    break;
            }
        }

        private async Task<DataTable> GetFarmersAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Name");
            dt.Columns.Add("Phone");

            try
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7184/api/Farmer/GetFarmerDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var users = JsonConvert.DeserializeObject<List<FarmerData>>(json);
                    if (users != null)
                    {
                        foreach (var u in users)
                        {
                            dt.Rows.Add(u.FarmerID, u.FarmerNIC, u.Farmername, u.FarmerPhoneNo);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Farmer_DB", "SELECT * FROM FarmerDetails", "ID", "NIC", "Name", "Phone");
        }

        static AdminDashboard()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
        }

        private async Task<DataTable> GetSuppliersAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Supplier Name");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Phone");

            try
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7032/api/Supplier/GetSupplierDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var users = JsonConvert.DeserializeObject<List<SupplierData>>(json);
                    if (users != null)
                    {
                        foreach (var u in users)
                        {
                            dt.Rows.Add(u.SupplierID, u.SupplierName, u.SupplierNIC, u.SupplierPhoneNo);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Supplier_DB", "SELECT * FROM SupplierDetails", "ID", "Supplier Name", "NIC", "Phone");
        }

        private async Task<DataTable> GetOfficersAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Officer Name");
            dt.Columns.Add("NIC");
            dt.Columns.Add("Phone");

            try
            {
                HttpResponseMessage response = await client.GetAsync("https://localhost:7227/api/Officer/GetOfficerDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var users = JsonConvert.DeserializeObject<List<OfficerData>>(json);
                    if (users != null)
                    {
                        foreach (var u in users)
                        {
                            dt.Rows.Add(u.OfficerID, u.OfficerName, u.OfficerNIC, u.OfficerPhoneNo);
                        }
                        return dt;
                    }
                }
            }
            catch
            {
            }

            return GetDatabaseTable("Officer_DB", "SELECT * FROM OfficerDetails", "ID", "Officer Name", "NIC", "Phone");
        }

        private DataTable GetDatabaseTable(string connectionStringName, string query, params string[] fallbackColumns)
        {
            DataTable dt = new DataTable();

            try
            {
                string connStr = GetConnectionString(connectionStringName);
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                Response.Write("<div style='color:red;background:#fee;padding:10px;'>DB Error (" + connectionStringName + " / " + query + "): " + ex.Message + "</div>");
                foreach (string col in fallbackColumns)
                {
                    dt.Columns.Add(col);
                }
                return dt;
            }
        }
    }
}