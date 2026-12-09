using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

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

        private string SupplierApiBaseUrl
        {
            get
            {
                string baseUrl = ConfigurationManager.AppSettings["SupplierApiBaseUrl"];
                return string.IsNullOrWhiteSpace(baseUrl) ? "https://localhost:7032/" : baseUrl.TrimEnd('/') + "/";
            }
        }

        static FarmerDashbord()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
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

                GetConfirmedQuotationIds();
                Dictionary<int, string> requestLocations = BindRequestsGrid();
                BindQuotationsGrid(requestLocations);
            }
        }

        private HashSet<int> GetConfirmedQuotationIds()
        {
            var confirmed = new HashSet<int>();

            if (ViewState["ConfirmedQuotationIds"] is HashSet<int> vsSet)
            {
                foreach (int id in vsSet) confirmed.Add(id);
            }

            if (Session["ConfirmedQuotationIds"] is HashSet<int> sessSet)
            {
                foreach (int id in sessSet) confirmed.Add(id);
            }

            if (!string.IsNullOrEmpty(ApiBaseUrl))
            {
                try
                {
                    string url = ApiBaseUrl + "api/Order/GetOrderDetails";
                    string json = _httpClient.GetStringAsync(url).GetAwaiter().GetResult();
                    var orders = _serializer.Deserialize<OrderApiItem[]>(json) ?? new OrderApiItem[0];

                    foreach (var o in orders)
                    {
                        if (o.QuotationID > 0)
                        {
                            confirmed.Add(o.QuotationID);
                        }
                    }
                }
                catch
                {
                    // Fallback to ViewState/Session if GetOrderDetails is unavailable
                }
            }

            ViewState["ConfirmedQuotationIds"] = confirmed;
            Session["ConfirmedQuotationIds"] = confirmed;
            return confirmed;
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Farmer";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnOrder_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Farmer";
            Response.Redirect("FarmerOrders.aspx", false);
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

        private Dictionary<int, string> BindRequestsGrid()
        {
            var requestLocations = new Dictionary<int, string>();

            if (string.IsNullOrEmpty(ApiBaseUrl))
                return requestLocations;

            string currentNic = CurrentFarmerNIC;
            if (string.IsNullOrEmpty(currentNic))
            {
                gvSupplyRequests.DataSource = null;
                gvSupplyRequests.DataBind();
                return requestLocations;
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
                    if (string.IsNullOrWhiteSpace(r.FarmerNIC) ||
                        !string.Equals(r.FarmerNIC.Trim(), currentNic, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    requestLocations[r.RequestID] = r.Location ?? string.Empty;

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

            return requestLocations;
        }

        private void BindQuotationsGrid(Dictionary<int, string> requestLocations)
        {
            if (gvFarmerQuotations == null)
                return;

            DataTable dt = new DataTable();
            dt.Columns.Add("QuotationID", typeof(int));
            dt.Columns.Add("RequestID", typeof(int));
            dt.Columns.Add("SupplierNIC", typeof(string));
            dt.Columns.Add("Item", typeof(string));
            dt.Columns.Add("Quantity", typeof(string));
            dt.Columns.Add("Price", typeof(string));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("Delivery Date", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            if (requestLocations == null || requestLocations.Count == 0)
            {
                gvFarmerQuotations.DataSource = dt;
                gvFarmerQuotations.DataBind();
                return;
            }

            try
            {
                string url = SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails";
                string json = _httpClient.GetStringAsync(url).GetAwaiter().GetResult();

                var rows = _serializer.Deserialize<QuotationItem[]>(json) ?? new QuotationItem[0];

                foreach (var q in rows)
                {
                    if (!requestLocations.TryGetValue(q.RequestID, out string reqLocation))
                    {
                        continue;
                    }

                    string statusVal = !string.IsNullOrWhiteSpace(q.QuotationStatus)
                        ? q.QuotationStatus
                        : (!string.IsNullOrWhiteSpace(q.Status) ? q.Status : "Pending");

                    if (!string.Equals(statusVal.Trim(), "Approved", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string priceText = q.Price > 0
                        ? "LKR " + q.Price.ToString("N2")
                        : (!string.IsNullOrWhiteSpace(q.QuotedPrice) ? q.QuotedPrice : "LKR 0.00");

                    string delivDate = DateTime.TryParse(q.DeliveryDate, out DateTime parsed)
                        ? parsed.ToString("yyyy-MM-dd")
                        : (q.DeliveryDate ?? "");

                    string finalLocation = !string.IsNullOrWhiteSpace(q.Location) ? q.Location : reqLocation;

                    dt.Rows.Add(
                        q.QuotationID,
                        q.RequestID,
                        q.SupplierNIC ?? "",
                        q.ItemName ?? q.Item ?? "",
                        q.Quantity ?? "",
                        priceText,
                        finalLocation,
                        delivDate,
                        statusVal
                    );
                }
            }
            catch (Exception ex)
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Error loading quotations from API: " + ex.Message;
                }
            }

            gvFarmerQuotations.DataSource = dt;
            gvFarmerQuotations.DataBind();
        }

        protected void gvFarmerQuotations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            Button btnConfirm = e.Row.FindControl("btnConfirmOrder") as Button;
            if (btnConfirm == null)
                return;

            DataRowView rowView = e.Row.DataItem as DataRowView;
            if (rowView == null)
                return;

            string status = rowView["Status"] != null ? rowView["Status"].ToString().Trim() : "";
            bool isApproved = string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase);

            btnConfirm.Visible = isApproved;

            HashSet<int> confirmedIds = GetConfirmedQuotationIds();
            int quotationId = rowView["QuotationID"] != DBNull.Value ? Convert.ToInt32(rowView["QuotationID"]) : 0;

            if (isApproved && confirmedIds.Contains(quotationId))
            {
                btnConfirm.Enabled = false;
                btnConfirm.Text = "Order Confirmed";
            }
        }

        protected void gvFarmerQuotations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ConfirmOrder")
                return;

            if (!int.TryParse(e.CommandArgument.ToString(), out int rowIndex) ||
                rowIndex < 0 ||
                rowIndex >= gvFarmerQuotations.Rows.Count)
            {
                return;
            }

            int quotationId = Convert.ToInt32(gvFarmerQuotations.DataKeys[rowIndex]["QuotationID"]);
            string itemName = gvFarmerQuotations.DataKeys[rowIndex]["Item"]?.ToString() ?? "";
            string quantityText = gvFarmerQuotations.DataKeys[rowIndex]["Quantity"]?.ToString() ?? "0";
            string priceText = gvFarmerQuotations.DataKeys[rowIndex]["Price"]?.ToString() ?? "0";
            string location = gvFarmerQuotations.DataKeys[rowIndex]["Location"]?.ToString() ?? "";
            string deliveryDate = gvFarmerQuotations.DataKeys[rowIndex]["Delivery Date"]?.ToString() ?? DateTime.Today.ToString("yyyy-MM-dd");

            decimal.TryParse(priceText.Replace("LKR", "").Replace(",", "").Trim(), out decimal parsedPrice);

            string errorMessage;
            bool saved = SaveOrderViaApi(
                quotationId,
                itemName,
                quantityText,
                parsedPrice,
                location,
                deliveryDate,
                out errorMessage);


            if (saved)
            {
                HashSet<int> confirmed = GetConfirmedQuotationIds();
                confirmed.Add(quotationId);
                ViewState["ConfirmedQuotationIds"] = confirmed;
                Session["ConfirmedQuotationIds"] = confirmed;

                Session["RequestStatusMsg"] = $"Order confirmed for Quotation #{quotationId} and saved to Farmer_DB!";
                Session["RequestStatusSuccess"] = true;

                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            else if (lblRequestStatus != null)
            {
                lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                lblRequestStatus.Text = "Failed to confirm order: " + errorMessage;
            }
        }

        private bool SaveOrderViaApi(
            int quotationId,
            string itemName,
            string quantityText,
            decimal price,
            string location,
            string deliveryDate,
            out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(ApiBaseUrl))
            {
                errorMessage = "FarmerApiBaseUrl is not configured in Web.config.";
                return false;
            }

            if (!int.TryParse(quantityText.Trim(), out int quantity) || quantity <= 0)
            {
                errorMessage = "Invalid Quantity value for order.";
                return false;
            }

            DateTime parsedDelivery = DateTime.TryParse(deliveryDate, out DateTime d)
                ? d
                : DateTime.Today;

            try
            {
                var payload = new
                {
                    QuotationID = quotationId,
                    ItemName = itemName,
                    Quantity = quantity,
                    Price = price,
                    Location = location,
                    DeliveryDate = parsedDelivery.ToString("yyyy-MM-dd"),
                    OrderStatus = "Confirmed"
                };

                string json = _serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = _httpClient
                    .PostAsync(ApiBaseUrl + "api/Order/AddOrder", content)
                    .GetAwaiter()
                    .GetResult();

                if (response.IsSuccessStatusCode)
                    return true;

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

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }

        protected void gvSupplyRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        public class OrderApiItem
        {
            public int OrderID { get; set; }
            public int QuotationID { get; set; }
            public string OrderStatus { get; set; }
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

        public class QuotationItem
        {
            public int QuotationID { get; set; }
            public int RequestID { get; set; }
            public string SupplierNIC { get; set; }
            public string ItemName { get; set; }
            public string Item { get; set; }
            public string Quantity { get; set; }
            public decimal Price { get; set; }
            public string Location { get; set; }
            public string QuotedPrice { get; set; }
            public string DeliveryDate { get; set; }
            public string QuotationStatus { get; set; }
            public string Status { get; set; }
        }
    }
}