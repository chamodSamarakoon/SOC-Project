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
    public partial class SupplierOrders : System.Web.UI.Page
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        private string CurrentSupplierNIC =>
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

        static SupplierOrders()
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblSupplierNic.Text = CurrentSupplierNIC;

                if (Session["OrderUpdateMsg"] != null)
                {
                    bool ok = Session["OrderUpdateSuccess"] != null && (bool)Session["OrderUpdateSuccess"];
                    lblStatus.ForeColor = ok ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    lblStatus.Text = Session["OrderUpdateMsg"].ToString();
                    Session.Remove("OrderUpdateMsg");
                    Session.Remove("OrderUpdateSuccess");
                }

                BindSupplierOrdersGrid();
            }
        }

        private void BindSupplierOrdersGrid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("OrderID", typeof(int));
            dt.Columns.Add("QuotationID", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(string));
            dt.Columns.Add("OrderStatus", typeof(string));
            dt.Columns.Add("DeliveryDate", typeof(string));

            string supplierNic = CurrentSupplierNIC;
            if (string.IsNullOrEmpty(supplierNic))
            {
                gvSupplierOrders.DataSource = dt;
                gvSupplierOrders.DataBind();
                return;
            }

            try
            {
                // 1. Collect QuotationIDs belonging to this supplier
                HashSet<int> myQuotationIds = new HashSet<int>();
                string quoteJson = _httpClient.GetStringAsync(SupplierApiBaseUrl + "api/Quotation/GetQuotationDetails")
                    .GetAwaiter().GetResult();
                var quoteRows = _serializer.Deserialize<QuotationRow[]>(quoteJson) ?? new QuotationRow[0];

                foreach (var q in quoteRows)
                {
                    if (!string.IsNullOrWhiteSpace(q.SupplierNIC) &&
                        string.Equals(q.SupplierNIC.Trim(), supplierNic, StringComparison.OrdinalIgnoreCase))
                    {
                        myQuotationIds.Add(q.QuotationID);
                    }
                }

                // 2. Load orders matching those QuotationIDs
                string orderJson = _httpClient.GetStringAsync(FarmerApiBaseUrl + "api/Order/GetOrderDetails")
                    .GetAwaiter().GetResult();
                var orderRows = _serializer.Deserialize<OrderRow[]>(orderJson) ?? new OrderRow[0];

                foreach (var o in orderRows)
                {
                    if (!myQuotationIds.Contains(o.QuotationID))
                        continue;

                    string deliv = DateTime.TryParse(o.DeliveryDate, out DateTime d)
                        ? d.ToString("yyyy-MM-dd")
                        : DateTime.Today.ToString("yyyy-MM-dd");

                    dt.Rows.Add(
                        o.OrderID,
                        o.QuotationID,
                        o.ItemName ?? "",
                        o.Quantity,
                        "LKR " + o.Price.ToString("N2"),
                        o.OrderStatus ?? "Confirmed",
                        deliv
                    );
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Error loading orders: " + ex.Message;
            }

            gvSupplierOrders.DataSource = dt;
            gvSupplierOrders.DataBind();
        }

        protected void gvSupplierOrders_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            DataRowView rowView = e.Row.DataItem as DataRowView;
            TextBox txtDate = e.Row.FindControl("txtDeliveryDate") as TextBox;
            if (rowView != null && txtDate != null)
            {
                txtDate.Text = rowView["DeliveryDate"]?.ToString() ?? DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        protected void gvSupplierOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "UpdateDeliveryDate")
                return;

            if (!int.TryParse(e.CommandArgument.ToString(), out int rowIndex) ||
                rowIndex < 0 || rowIndex >= gvSupplierOrders.Rows.Count)
                return;

            int orderId = Convert.ToInt32(gvSupplierOrders.DataKeys[rowIndex]["OrderID"]);
            int quotationId = Convert.ToInt32(gvSupplierOrders.DataKeys[rowIndex]["QuotationID"]);
            string orderStatus = gvSupplierOrders.DataKeys[rowIndex]["OrderStatus"]?.ToString() ?? "Confirmed";

            TextBox txtDate = gvSupplierOrders.Rows[rowIndex].FindControl("txtDeliveryDate") as TextBox;
            if (txtDate == null || !DateTime.TryParse(txtDate.Text.Trim(), out DateTime newDeliveryDate))
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Please select a valid Delivery Date.";
                return;
            }

            try
            {
                var payload = new
                {
                    OrderID = orderId,
                    QuotationID = quotationId,
                    DeliveryDate = newDeliveryDate.ToString("yyyy-MM-dd"),
                    OrderStatus = orderStatus
                };

                string json = _serializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = _httpClient
                    .PutAsync(FarmerApiBaseUrl + "api/Order/UpdateOrder", content)
                    .GetAwaiter().GetResult();

                if (response.IsSuccessStatusCode)
                {
                    Session["OrderUpdateMsg"] = $"Delivery date updated for Order #{orderId} to {newDeliveryDate:yyyy-MM-dd}.";
                    Session["OrderUpdateSuccess"] = true;
                    Response.Redirect(Request.RawUrl, false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = $"Update failed (HTTP {(int)response.StatusCode}): {body}";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Error updating delivery date: " + ex.Message;
            }
        }

        protected void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("SuplierDashboard.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        public class QuotationRow
        {
            public int QuotationID { get; set; }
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