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
            DataTable dt = new DataTable();
            dt.Columns.Add("RequestID", typeof(int));
            dt.Columns.Add("FarmerNIC", typeof(string));
            dt.Columns.Add("Item", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("PreferredDate", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            try
            {
                // Adjust route if your supply requests endpoint uses a different action name
                HttpResponseMessage response = await _httpClient.GetAsync(FarmerApiBaseUrl + "api/SupplyReq/GetSupplyReqDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var rows = _serializer.Deserialize<SupplyRequestItem[]>(json) ?? new SupplyRequestItem[0];

                    foreach (var r in rows)
                    {
                        string prefDate = DateTime.TryParse(r.PreferredDate, out DateTime parsed)
                            ? parsed.ToString("yyyy-MM-dd")
                            : (r.PreferredDate ?? "");

                        dt.Rows.Add(
                            r.RequestID,
                            r.FarmerNIC ?? "",
                            r.ItemName ?? "",
                            r.Quantity,
                            r.Location ?? "",
                            prefDate,
                            string.IsNullOrWhiteSpace(r.RequestStatus) ? (r.Status ?? "Pending") : r.RequestStatus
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

            gvAllRequests.DataSource = dt;
            gvAllRequests.DataBind();
        }

        private async Task BindQuotationsGridAsync()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("QuotationID", typeof(int));
            dt.Columns.Add("Supplier", typeof(string));
            dt.Columns.Add("Item", typeof(string));
            dt.Columns.Add("Price", typeof(string));
            dt.Columns.Add("DeliveryDate", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            try
            {
                // Adjust route to match your Quotation controller GET endpoint
                HttpResponseMessage response = await _httpClient.GetAsync(SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var rows = _serializer.Deserialize<QuotationItem[]>(json) ?? new QuotationItem[0];

                    foreach (var q in rows)
                    {
                        if (!string.IsNullOrEmpty(CurrentSupplierNIC) &&
                            !string.IsNullOrEmpty(q.SupplierNIC) &&
                            !string.Equals(q.SupplierNIC.Trim(), CurrentSupplierNIC, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        string supplierLabel = !string.IsNullOrWhiteSpace(q.SupplierName)
                            ? q.SupplierName
                            : (!string.IsNullOrWhiteSpace(q.SupplierNIC) ? q.SupplierNIC : CurrentSupplierNIC);

                        string priceText = !string.IsNullOrWhiteSpace(q.QuotedPrice)
                            ? q.QuotedPrice
                            : (q.Price > 0 ? "LKR " + q.Price.ToString("N2") : "LKR 0.00");

                        string delivDate = DateTime.TryParse(q.DeliveryDate, out DateTime parsed)
                            ? parsed.ToString("yyyy-MM-dd")
                            : (q.DeliveryDate ?? "");

                        dt.Rows.Add(
                            q.QuotationID,
                            supplierLabel,
                            q.ItemName ?? q.Item ?? "",
                            priceText,
                            delivDate,
                            string.IsNullOrWhiteSpace(q.Status) ? "Submitted" : q.Status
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

        protected void btnSubmitQuote_Click(object sender, EventArgs e)
        {
            string item = txtQuoteItem.Text.Trim();
            string priceText = txtQuotePrice.Text.Trim();
            string deliveryDate = txtDeliveryDate.Text.Trim();

            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(priceText))
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter item name and price.";
                return;
            }

            if (!decimal.TryParse(priceText, out decimal parsedPrice) || parsedPrice <= 0)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter a valid positive number for Quoted Price.";
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(() => SubmitQuotationAsync(item, parsedPrice, deliveryDate)));
        }

        private async Task SubmitQuotationAsync(string item, decimal price, string deliveryDate)
        {
            try
            {
                var payload = new
                {
                    SupplierNIC = CurrentSupplierNIC,
                    ItemName = item,
                    Price = price,
                    QuotedPrice = price.ToString("0.##"),
                    DeliveryDate = string.IsNullOrWhiteSpace(deliveryDate) ? DateTime.Today.ToString("yyyy-MM-dd") : deliveryDate,
                    Status = "Submitted"
                };

                string json = _serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Adjust route to match your Quotation controller POST endpoint
                HttpResponseMessage response = await _httpClient.PostAsync(SupplierApiBaseUrl + "api/Quotation/AddQuotation", content);
                if (response.IsSuccessStatusCode)
                {
                    Session["QuoteStatusMsg"] = "Quotation submitted via API successfully!";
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
            public int Quantity { get; set; }
            public string Location { get; set; }
            public string PreferredDate { get; set; }
            public string Status { get; set; }
            public string RequestStatus { get; set; }
        }

        public class QuotationItem
        {
            public int QuotationID { get; set; }
            public string SupplierNIC { get; set; }
            public string SupplierName { get; set; }
            public string ItemName { get; set; }
            public string Item { get; set; }
            public string QuotedPrice { get; set; }
            public decimal Price { get; set; }
            public string DeliveryDate { get; set; }
            public string Status { get; set; }
        }
    }
}