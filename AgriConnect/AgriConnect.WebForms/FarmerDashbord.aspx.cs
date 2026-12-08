using System;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace AgriConnect.WebForms
{
    public partial class FarmerDashbord : System.Web.UI.Page
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        private string CurrentFarmerNIC
        {
            get
            {
                return Session["SavedNIC"] != null ? Session["SavedNIC"].ToString().Trim() : string.Empty;
            }
        }

        private string ApiBaseUrl
        {
            get
            {
                string baseUrl = ConfigurationManager.AppSettings["FarmerApiBaseUrl"];
                return string.IsNullOrWhiteSpace(baseUrl) ? string.Empty : baseUrl.TrimEnd('/') + "/";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SavedRole"] == null || string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
            {
                Session["SavedRole"] = "Farmer";
            }

            if (!IsPostBack)
            {
                lblFarmerEmail.Text = CurrentFarmerNIC;
                txtPreferredDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                if (Session["RequestStatusMsg"] != null && lblRequestStatus != null)
                {
                    bool isSuccess = Session["RequestStatusSuccess"] != null && (bool)Session["RequestStatusSuccess"];
                    lblRequestStatus.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    lblRequestStatus.Text = Session["RequestStatusMsg"].ToString();
                    Session.Remove("RequestStatusMsg");
                    Session.Remove("RequestStatusSuccess");
                }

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
            string farmerNic = CurrentFarmerNIC;
            if (string.IsNullOrEmpty(farmerNic))
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Session expired or Farmer NIC not found. Please log in again.";
                }
                return;
            }

            string item = txtItemName != null ? txtItemName.Text.Trim() : string.Empty;
            string qtyText = txtQuantity != null ? txtQuantity.Text.Trim() : string.Empty;
            string location = txtLocation != null ? txtLocation.Text.Trim() : string.Empty;
            string status = "Pending";

            DateTime preferredDate;
            string rawDate = txtPreferredDate != null ? txtPreferredDate.Text.Trim() : string.Empty;
            if (!DateTime.TryParse(rawDate, out preferredDate))
            {
                preferredDate = DateTime.Today;
            }

            int quantity;
            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(qtyText) || string.IsNullOrEmpty(location))
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Please enter item name, quantity, and location.";
                }
                return;
            }

            if (!int.TryParse(qtyText, out quantity) || quantity <= 0)
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Please enter a valid whole number for Quantity (e.g., 50).";
                }
                return;
            }

            string errorMessage;
            bool savedViaApi = SaveSupplyRequestViaApi(
                farmerNic,
                item,
                quantity,
                location,
                preferredDate,
                status,
                out errorMessage);

            if (savedViaApi)
            {
                Session["RequestStatusMsg"] = "Supply request saved via API (Status: Pending)!";
                Session["RequestStatusSuccess"] = true;

                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            else if (lblRequestStatus != null)
            {
                lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                lblRequestStatus.Text = "API save failed: " + errorMessage;
            }
        }

        private bool SaveSupplyRequestViaApi(
            string farmerNic,
            string item,
            int quantity,
            string location,
            DateTime preferredDate,
            string status,
            out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(ApiBaseUrl))
            {
                errorMessage = "FarmerApiBaseUrl is not configured in Web.config.";
                return false;
            }

            try
            {
                var payload = new
                {
                    FarmerNIC = farmerNic,
                    ItemName = item,
                    Quantity = quantity,
                    Location = location,
                    PreferredDate = preferredDate.ToString("yyyy-MM-dd"),
                    RequestStatus = status
                };

                string json = _serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = _httpClient
                    .PostAsync(ApiBaseUrl + "api/SupplyReq/AddSupplyReq", content)
                    .GetAwaiter()
                    .GetResult();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                errorMessage = $"HTTP {(int)response.StatusCode}: {body}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private void BindRequestsGrid()
        {
            if (string.IsNullOrEmpty(ApiBaseUrl))
                return;

            string currentNic = CurrentFarmerNIC;
            if (string.IsNullOrEmpty(currentNic))
            {
                gvSupplyRequests.DataSource = null;
                gvSupplyRequests.DataBind();
                return;
            }

            try
            {
                string url = ApiBaseUrl + "api/SupplyReq/GetSupplyReqDetails";
                string json = _httpClient.GetStringAsync(url).GetAwaiter().GetResult();

                var rows = _serializer.Deserialize<SupplyReqItem[]>(json) ?? new SupplyReqItem[0];

                DataTable dt = new DataTable();
                dt.Columns.Add("RequestID", typeof(int));
                dt.Columns.Add("Item", typeof(string));
                dt.Columns.Add("Quantity", typeof(int));
                dt.Columns.Add("Location", typeof(string));
                dt.Columns.Add("Preferred Date", typeof(string));
                dt.Columns.Add("Status", typeof(string));

                foreach (var r in rows)
                {
                    // Only show requests belonging to the currently logged-in farmer
                    if (string.IsNullOrWhiteSpace(r.FarmerNIC) ||
                        !string.Equals(r.FarmerNIC.Trim(), currentNic, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string prefDate = DateTime.TryParse(r.PreferredDate, out DateTime parsed)
                        ? parsed.ToString("yyyy-MM-dd")
                        : r.PreferredDate;

                    dt.Rows.Add(r.RequestID, r.ItemName, r.Quantity, r.Location, prefDate, r.RequestStatus);
                }

                gvSupplyRequests.DataSource = dt;
                gvSupplyRequests.DataBind();
            }
            catch (Exception ex)
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Error loading requests from API: " + ex.Message;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }

        protected void gvSupplyRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        public class SupplyReqItem
        {
            public int RequestID { get; set; }
            public string FarmerNIC { get; set; }
            public string ItemName { get; set; }
            public int Quantity { get; set; }
            public string Location { get; set; }
            public string PreferredDate { get; set; }
            public string RequestStatus { get; set; }
        }
    }
}