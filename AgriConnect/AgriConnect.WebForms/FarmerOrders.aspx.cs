using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace AgriConnect.WebForms
{
    public partial class FarmerOrders : System.Web.UI.Page
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        private string CurrentFarmerNIC =>
            Session["SavedNIC"] != null ? Session["SavedNIC"].ToString().Trim() : string.Empty;

        private string FarmerApiBaseUrl
        {
            get
            {
                string url = ConfigurationManager.AppSettings["FarmerApiBaseUrl"];
                return string.IsNullOrWhiteSpace(url) ? "https://localhost:7184/" : url.TrimEnd('/') + "/";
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

        static FarmerOrders()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblFarmerNic.Text = CurrentFarmerNIC;
                BindFarmerOrdersGrid();
            }
        }

        private void BindFarmerOrdersGrid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("OrderID", typeof(int));
            dt.Columns.Add("QuotationID", typeof(int));
            dt.Columns.Add("SupplierNIC", typeof(string));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(string));
            dt.Columns.Add("DeliveryDate", typeof(string));
            dt.Columns.Add("OrderStatus", typeof(string));

            string farmerNic = CurrentFarmerNIC;
            if (string.IsNullOrEmpty(farmerNic))
            {
                gvFarmerOrders.DataSource = dt;
                gvFarmerOrders.DataBind();
                return;
            }

            try
            {
                // 1. Collect RequestIDs belonging to this farmer
                HashSet<int> myRequestIds = new HashSet<int>();
                string reqJson = _httpClient.GetStringAsync(FarmerApiBaseUrl + "api/SupplyReq/GetSupplyReqDetails")
                    .GetAwaiter().GetResult();
                var reqRows = _serializer.Deserialize<SupplyReqRow[]>(reqJson) ?? new SupplyReqRow[0];
                foreach (var r in reqRows)
                {
                    if (!string.IsNullOrWhiteSpace(r.FarmerNIC) &&
                        string.Equals(r.FarmerNIC.Trim(), farmerNic, StringComparison.OrdinalIgnoreCase))
                    {
                        myRequestIds.Add(r.RequestID);
                    }
                }

                // 2. Map QuotationID -> SupplierNIC for this farmer's requests
                Dictionary<int, string> quotationSuppliers = new Dictionary<int, string>();
                string quoteJson = _httpClient.GetStringAsync(SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails")
                    .GetAwaiter().GetResult();
                var quoteRows = _serializer.Deserialize<QuotationRow[]>(quoteJson) ?? new QuotationRow[0];
                foreach (var q in quoteRows)
                {
                    if (myRequestIds.Contains(q.RequestID))
                    {
                        quotationSuppliers[q.QuotationID] = q.SupplierNIC ?? "";
                    }
                }

                // 3. Load orders and keep those matching this farmer's quotations
                string orderJson = _httpClient.GetStringAsync(FarmerApiBaseUrl + "api/Order/GetOrderDetails")
                    .GetAwaiter().GetResult();
                var orderRows = _serializer.Deserialize<OrderRow[]>(orderJson) ?? new OrderRow[0];

                foreach (var o in orderRows)
                {
                    if (!quotationSuppliers.TryGetValue(o.QuotationID, out string supplierNic))
                        continue;

                    string deliv = DateTime.TryParse(o.DeliveryDate, out DateTime d)
                        ? d.ToString("yyyy-MM-dd")
                        : (o.DeliveryDate ?? "");

                    dt.Rows.Add(
                        o.OrderID,
                        o.QuotationID,
                        supplierNic,
                        o.ItemName ?? "",
                        o.Quantity,
                        "LKR " + o.Price.ToString("N2"),
                        deliv,
                        o.OrderStatus ?? "Confirmed"
                    );
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Error loading orders: " + ex.Message;
            }

            gvFarmerOrders.DataSource = dt;
            gvFarmerOrders.DataBind();
        }

        protected void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("FarmerDashbord.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        public class SupplyReqRow
        {
            public int RequestID { get; set; }
            public string FarmerNIC { get; set; }
        }

        public class QuotationRow
        {
            public int QuotationID { get; set; }
            public int RequestID { get; set; }
            public string SupplierNIC { get; set; }
        }

        public class OrderRow
        {
            public int OrderID { get; set; }
            public int QuotationID { get; set; }
            public string ItemName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public string DeliveryDate { get; set; }
            public string OrderStatus { get; set; }
        }
    }
}