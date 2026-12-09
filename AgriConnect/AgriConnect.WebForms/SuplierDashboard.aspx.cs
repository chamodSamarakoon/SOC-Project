using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace AgriConnect.WebForms
{
    public partial class SuplierDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        private string CurrentSupplierNIC
        {
            get
            {
                return Session["SavedNIC"] != null ? Session["SavedNIC"].ToString().Trim() : string.Empty;
            }
        }

        private string SupplierApiBaseUrl
        {
            get
            {
                string url = ConfigurationManager.AppSettings["SupplierApiBaseUrl"];
                return string.IsNullOrWhiteSpace(url) ? "https://localhost:7032/" : url.TrimEnd('/') + "/";
            }
        }

        private string FarmerApiBaseUrl
        {
            get
            {
                string url = ConfigurationManager.AppSettings["FarmerApiBaseUrl"];
                return string.IsNullOrWhiteSpace(url) ? "https://localhost:7184/" : url.TrimEnd('/') + "/";
            }
        }

        private Dictionary<int, string> RequestLocations
        {
            get
            {
                return ViewState["RequestLocations"] as Dictionary<int, string> ?? new Dictionary<int, string>();
            }
            set
            {
                ViewState["RequestLocations"] = value;
            }
        }

        static SuplierDashboard()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SavedRole"] == null || string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
            {
                Session["SavedRole"] = "Supplier";
            }

            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(CurrentSupplierNIC))
                {
                    lblSupplierEmail.Text = CurrentSupplierNIC;
                }

                if (Session["QuoteStatusMsg"] != null && lblQuoteStatus != null)
                {
                    bool isSuccess = Session["QuoteStatusSuccess"] != null && (bool)Session["QuoteStatusSuccess"];
                    lblQuoteStatus.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    lblQuoteStatus.Text = Session["QuoteStatusMsg"].ToString();
                    Session.Remove("QuoteStatusMsg");
                    Session.Remove("QuoteStatusSuccess");
                }

                RegisterAsyncTask(new PageAsyncTask(LoadDashboardAsync));
            }
        }

        private async Task LoadDashboardAsync()
        {
            await BindRequestsGridAsync();
            await BindQuotationsGridAsync();
        }

        private async Task BindRequestsGridAsync()
        {
            var locationMap = new Dictionary<int, string>();

            DataTable dt = new DataTable();
            dt.Columns.Add("RequestID", typeof(int));
            dt.Columns.Add("FarmerNIC", typeof(string));
            dt.Columns.Add("Item", typeof(string));
            dt.Columns.Add("Quantity", typeof(string));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("PreferredDate", typeof(string));

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(FarmerApiBaseUrl + "api/SupplyReq/GetSupplyReqDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var rows = _serializer.Deserialize<SupplyRequestItem[]>(json) ?? new SupplyRequestItem[0];

                    foreach (var r in rows)
                    {
                        string statusVal = !string.IsNullOrWhiteSpace(r.RequestStatus)
                            ? r.RequestStatus.Trim()
                            : (r.Status ?? "").Trim();

                        // Only show supply requests approved by the officer
                        if (!string.Equals(statusVal, "Approved", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        string loc = r.Location ?? "";
                        locationMap[r.RequestID] = loc;

                        string prefDate = DateTime.TryParse(r.PreferredDate, out DateTime parsed)
                            ? parsed.ToString("yyyy-MM-dd")
                            : (r.PreferredDate ?? "");

                        dt.Rows.Add(
                            r.RequestID,
                            r.FarmerNIC ?? "",
                            r.ItemName ?? "",
                            r.Quantity ?? "",
                            loc,
                            prefDate
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                if (lblQuoteStatus != null)
                {
                    lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                    lblQuoteStatus.Text = "Error loading supply requests from API: " + ex.Message;
                }
            }

            RequestLocations = locationMap;
            gvAllRequests.DataSource = dt;
            gvAllRequests.DataBind();
        }

        private async Task BindQuotationsGridAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("QuotationID", typeof(int));
            dt.Columns.Add("RequestID", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(string));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("DeliveryDate", typeof(string));
            dt.Columns.Add("QuotationStatus", typeof(string));

            string currentNic = CurrentSupplierNIC;
            if (string.IsNullOrEmpty(currentNic))
            {
                gvQuotations.DataSource = dt;
                gvQuotations.DataBind();
                return;
            }

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var rows = _serializer.Deserialize<QuotationItem[]>(json) ?? new QuotationItem[0];

                    foreach (var q in rows)
                    {
                        // Only show quotations submitted by the currently logged-in supplier
                        if (string.IsNullOrWhiteSpace(q.SupplierNIC) ||
                            !string.Equals(q.SupplierNIC.Trim(), currentNic, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        string priceText = q.Price > 0
                            ? "LKR " + q.Price.ToString("N2")
                            : (!string.IsNullOrWhiteSpace(q.QuotedPrice) ? q.QuotedPrice : "LKR 0.00");

                        string delivDate = DateTime.TryParse(q.DeliveryDate, out DateTime parsed)
                            ? parsed.ToString("yyyy-MM-dd")
                            : (q.DeliveryDate ?? "");

                        string statusVal = !string.IsNullOrWhiteSpace(q.QuotationStatus)
                            ? q.QuotationStatus
                            : (!string.IsNullOrWhiteSpace(q.Status) ? q.Status : "Pending");

                        string loc = !string.IsNullOrWhiteSpace(q.Location)
                            ? q.Location
                            : (RequestLocations.TryGetValue(q.RequestID, out string reqLoc) ? reqLoc : "");

                        dt.Rows.Add(
                            q.QuotationID,
                            q.RequestID,
                            q.ItemName ?? q.Item ?? "",
                            q.Quantity ?? 0,
                            priceText,
                            loc,
                            delivDate,
                            statusVal
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                if (lblQuoteStatus != null)
                {
                    lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                    lblQuoteStatus.Text = "Error loading quotations from API: " + ex.Message;
                }
            }

            gvQuotations.DataSource = dt;
            gvQuotations.DataBind();
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Supplier";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void SupplierOrder_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Supplier";
            Response.Redirect("SupplierOrders.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSubmitQuote_Click(object sender, EventArgs e)
        {
            string requestIdText = txtQuoteRequestId.Text.Trim();
            string itemName = txtQuoteItem.Text.Trim();
            string quantityText = txtQuoteQuantity.Text.Trim();
            string priceText = txtQuotePrice.Text.Trim();
            string deliveryDate = txtDeliveryDate.Text.Trim();

            if (!int.TryParse(requestIdText, out int requestId) || requestId <= 0)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter a valid numeric Request ID.";
                return;
            }

            if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(quantityText) || string.IsNullOrEmpty(priceText))
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please fill in Request ID, Item Name, Quantity, and Price.";
                return;
            }

            if (!int.TryParse(quantityText, out int parsedQuantity) || parsedQuantity <= 0)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter a valid positive whole number for Quantity.";
                return;
            }

            if (!decimal.TryParse(priceText, out decimal parsedPrice) || parsedPrice <= 0)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter a valid positive number for Price.";
                return;
            }

            string formattedDate = DateTime.TryParse(deliveryDate, out DateTime parsedDate)
                ? parsedDate.ToString("yyyy-MM-dd")
                : DateTime.Today.ToString("yyyy-MM-dd");

            string location = RequestLocations.TryGetValue(requestId, out string reqLoc) && !string.IsNullOrWhiteSpace(reqLoc)
                ? reqLoc
                : "Kurunegala";

            RegisterAsyncTask(new PageAsyncTask(() =>
                SubmitQuotationAsync(requestId, itemName, parsedQuantity, parsedPrice, location, formattedDate)));
        }

        private async Task SubmitQuotationAsync(int requestId, string itemName, int quantity, decimal price, string location, string deliveryDate)
        {
            try
            {
                var payload = new
                {
                    RequestID = requestId,
                    SupplierNIC = CurrentSupplierNIC,
                    ItemName = itemName,
                    Quantity = quantity,
                    Price = price,
                    Location = location,
                    DeliveryDate = deliveryDate,
                    QuotationStatus = "Pending"
                };

                string json = _serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(SupplierApiBaseUrl + "api/Quotation/AddQuotation", content);
                if (response.IsSuccessStatusCode)
                {
                    Session["QuoteStatusMsg"] = "Quotation submitted with Pending status!";
                    Session["QuoteStatusSuccess"] = true;

                    Response.Redirect(Request.RawUrl, false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                string body = await response.Content.ReadAsStringAsync();
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = $"API save failed (HTTP {(int)response.StatusCode}): {body}";
            }
            catch (Exception ex)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Error submitting quotation via API: " + ex.Message;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnViewCropListing_Click(object sender, EventArgs e)
        {
            OpenDesktopApp("croplisting");
        }

        protected void btnManageInventory_Click(object sender, EventArgs e)
        {
            OpenDesktopApp("inventory");
        }

        private void OpenDesktopApp(string formName)
        {
            try
            {
                string targetFile = ResolveDesktopTargetPath();

                if (string.IsNullOrEmpty(targetFile))
                {
                    lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                    lblQuoteStatus.Text = "AgriConnect.Desktop build output was not found. Please rebuild AgriConnect.Desktop.";
                    return;
                }

                ProcessStartInfo startInfo;

                if (targetFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = targetFile,
                        Arguments = formName,
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = true
                    };
                }
                else
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = "dotnet",
                        Arguments = $"\"{targetFile}\" {formName}",
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                }

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Error: " + ex.Message;
            }
        }

        private string ResolveDesktopTargetPath()
        {
            DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~"));

            for (int level = 0; level < 5 && dir != null; level++)
            {
                string desktopBin = Path.Combine(dir.FullName, "AgriConnect.Desktop", "bin");
                if (Directory.Exists(desktopBin))
                {
                    string[] exeMatches = Directory.GetFiles(desktopBin, "AgriConnect.Desktop.exe", SearchOption.AllDirectories);
                    if (exeMatches.Length > 0)
                    {
                        return exeMatches[0];
                    }

                    string[] dllMatches = Directory.GetFiles(desktopBin, "AgriConnect.Desktop.dll", SearchOption.AllDirectories);
                    foreach (string dll in dllMatches)
                    {
                        if (!dll.Contains(@"\ref\"))
                        {
                            return dll;
                        }
                    }
                }

                dir = dir.Parent;
            }

            return null;
        }

        public class SupplyRequestItem
        {
            public int RequestID { get; set; }
            public string FarmerNIC { get; set; }
            public string ItemName { get; set; }
            public string Quantity { get; set; }
            public string Location { get; set; }
            public string PreferredDate { get; set; }
            public string Status { get; set; }
            public string RequestStatus { get; set; }
        }

        public class QuotationItem
        {
            public int QuotationID { get; set; }
            public int RequestID { get; set; }
            public string SupplierNIC { get; set; }
            public string ItemName { get; set; }
            public string Item { get; set; }
            public int? Quantity { get; set; }
            public decimal Price { get; set; }
            public string Location { get; set; }
            public string QuotedPrice { get; set; }
            public string DeliveryDate { get; set; }
            public string QuotationStatus { get; set; }
            public string Status { get; set; }
        }


    }
}