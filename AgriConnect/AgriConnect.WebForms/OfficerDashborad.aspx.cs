using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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
            public string PreferredDate { get; set; }
            public string Status { get; set; }
            public string RequestStatus { get; set; }
        }

        private class QuotationApiItem
        {
            public int QuotationID { get; set; }
            public int RequestID { get; set; }
            public string SupplierName { get; set; }
            public string SupplierNIC { get; set; }
            public string Item { get; set; }
            public string ItemName { get; set; }
            public string Quantity { get; set; }
            public string QuotedPrice { get; set; }
            public decimal Price { get; set; }
            public string DeliveryDate { get; set; }
            public string QuotationStatus { get; set; }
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

        private string FarmerApiBaseUrl
        {
            get { return GetBaseUrl("FarmerApiBaseUrl", "https://localhost:7184/"); }
        }

        private string SupplierApiBaseUrl
        {
            get { return GetBaseUrl("SupplierApiBaseUrl", "https://localhost:7032/"); }
        }

        private string OfficerApiBaseUrl
        {
            get { return GetBaseUrl("OfficerApiBaseUrl", "https://localhost:7227/"); }
        }

        static OfficerDashboard()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadDashboardDataAsync));
            }
        }

        private string GetBaseUrl(string appSettingKey, string fallbackUrl)
        {
            string val = ConfigurationManager.AppSettings[appSettingKey];
            string target = string.IsNullOrWhiteSpace(val) ? fallbackUrl : val.Trim();
            return target.TrimEnd('/') + "/";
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

            string[] apiUrls = new string[]
            {
                FarmerApiBaseUrl + "api/SupplyReq/GetSupplyReqDetails",
                SupplierApiBaseUrl + "api/Supplier/GetAllSupplierRequests",
                FarmerApiBaseUrl + "api/Farmer/GetAllSupplyRequests"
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
                        if (items != null)
                        {
                            foreach (var r in items)
                            {
                                int id = r.RequestID > 0 ? r.RequestID : r.SupplierRequestID;
                                string nic = !string.IsNullOrWhiteSpace(r.FarmerNIC) ? r.FarmerNIC : (r.NIC ?? "");
                                string item = !string.IsNullOrWhiteSpace(r.ItemName) ? r.ItemName : (r.Item ?? "");
                                string rawDate = !string.IsNullOrWhiteSpace(r.RequestDate) ? r.RequestDate : r.PreferredDate;
                                string status = !string.IsNullOrWhiteSpace(r.RequestStatus)
                                    ? r.RequestStatus
                                    : (!string.IsNullOrWhiteSpace(r.Status) ? r.Status : "Pending");

                                dt.Rows.Add(
                                    id > 0 ? id.ToString() : "",
                                    nic,
                                    item,
                                    r.Quantity ?? "",
                                    r.Location ?? "",
                                    FormatDateString(rawDate),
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
                    // Try next API endpoint
                }
            }

            SupplyRequestsTable = dt;
        }

        private async Task LoadQuotationsAsync()
        {
            DataTable dt = CreateQuotationsSchema();

            string[] apiUrls = new string[]
            {
                SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails",
                SupplierApiBaseUrl + "api/Quotation/GetAllQuotations",
                OfficerApiBaseUrl + "api/Officer/GetAllQuotations"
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
                        if (items != null)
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
                    // Try next API endpoint
                }
            }

            QuotationsTable = dt;
        }

        private async Task<bool> UpdateSupplyRequestStatusViaApiAsync(string requestId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(requestId) || !int.TryParse(requestId, out int parsedId))
                return false;

            try
            {
                var payload = new
                {
                    RequestID = parsedId,
                    RequestStatus = newStatus,
                    Status = newStatus
                };

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync(FarmerApiBaseUrl + "api/SupplyReq/UpdateSupplyReq", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> UpdateQuotationStatusViaApiAsync(string quotationId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(quotationId) || !int.TryParse(quotationId, out int parsedId))
                return false;

            try
            {
                var payload = new
                {
                    QuotationID = parsedId,
                    QuotationStatus = newStatus,
                    Status = newStatus
                };

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync(SupplierApiBaseUrl + "api/Quotation/UpdateQuotation", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> SaveVerificationViaApiAsync(string verificationType, string recordId, string decisionStatus)
        {
            if (string.IsNullOrWhiteSpace(recordId) || !int.TryParse(recordId, out int parsedId))
                return false;

            try
            {
                var payload = new
                {
                    VerificationType = verificationType,
                    VerificationTypeId = parsedId,
                    Status = decisionStatus
                };

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Adjust route if your Verification controller uses a different action name
                HttpResponseMessage response = await client.PostAsync(OfficerApiBaseUrl + "api/Verification/AddVerification", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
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
            string newStatus = e.CommandName == "ApproveSupplier" ? "Approved" :
                               e.CommandName == "DeclineSupplier" ? "Declined" : null;
            if (newStatus == null) return;

            string verificationStatus = e.CommandName == "ApproveSupplier" ? "approve" : "decline";
            RegisterAsyncTask(new PageAsyncTask(() => HandleSupplyRequestCommandAsync(targetId, newStatus, verificationStatus)));
        }

        private async Task HandleSupplyRequestCommandAsync(string targetId, string newStatus, string verificationStatus)
        {
            DataTable dt = SupplyRequestsTable;
            if (dt == null) return;

            bool apiUpdated = await UpdateSupplyRequestStatusViaApiAsync(targetId, newStatus);
            bool verificationSaved = await SaveVerificationViaApiAsync("Supply request", targetId, verificationStatus);

            foreach (DataRow row in dt.Rows)
            {
                if (row["RequestID"].ToString() == targetId)
                {
                    row["Status"] = newStatus;
                    break;
                }
            }

            string verificationNote = verificationSaved
                ? "Logged in Verification table."
                : "Verification log failed.";

            ShowStatus(
                apiUpdated
                    ? $"Supply Request {targetId} has been {newStatus} via API. {verificationNote}"
                    : $"Supply Request {targetId} marked as {newStatus} (API update failed). {verificationNote}",
                newStatus == "Declined"
            );

            SupplyRequestsTable = dt;
            BindGrids();
        }

        protected void gvQuotations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string quotationId = e.CommandArgument.ToString();
            string newStatus = e.CommandName == "ApproveQuotation" ? "Approved" :
                               e.CommandName == "DeclineQuotation" ? "Declined" : null;
            if (newStatus == null) return;

            string verificationStatus = e.CommandName == "ApproveQuotation" ? "approve" : "decline";
            RegisterAsyncTask(new PageAsyncTask(() => HandleQuotationCommandAsync(quotationId, newStatus, verificationStatus)));
        }

        private async Task HandleQuotationCommandAsync(string quotationId, string newStatus, string verificationStatus)
        {
            DataTable dt = QuotationsTable;
            if (dt == null) return;

            bool apiUpdated = await UpdateQuotationStatusViaApiAsync(quotationId, newStatus);
            bool verificationSaved = await SaveVerificationViaApiAsync("quotation", quotationId, verificationStatus);

            foreach (DataRow row in dt.Rows)
            {
                if (row["QuotationID"].ToString() == quotationId)
                {
                    row["Status"] = newStatus;
                    break;
                }
            }

            string verificationNote = verificationSaved
                ? "Logged in Verification table."
                : "Verification log failed.";

            ShowStatus(
                apiUpdated
                    ? $"Quotation {quotationId} has been {newStatus} via API. {verificationNote}"
                    : $"Quotation {quotationId} marked as {newStatus} (API update failed). {verificationNote}",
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