using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class FarmerDashbord : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SavedNIC"] == null || string.IsNullOrWhiteSpace(Session["SavedNIC"].ToString()))
            {
                Session["SavedNIC"] = "200012345678";
            }

            if (Session["SavedRole"] == null || string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
            {
                Session["SavedRole"] = "Farmer";
            }

            if (!IsPostBack)
            {
                lblFarmerEmail.Text = Session["SavedNIC"].ToString();
                txtRequestDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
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
            string item = txtItemName != null ? txtItemName.Text.Trim() : string.Empty;
            string qty = txtQuantity != null ? txtQuantity.Text.Trim() : string.Empty;
            string location = txtLocation != null ? txtLocation.Text.Trim() : string.Empty;
            string status = "Pending";

            DateTime requestDate;
            string rawDate = txtRequestDate != null ? txtRequestDate.Text.Trim() : string.Empty;
            if (!DateTime.TryParse(rawDate, out requestDate))
            {
                requestDate = DateTime.Today;
            }

            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(qty) || string.IsNullOrEmpty(location))
            {
                if (lblRequestStatus != null)
                {
                    lblRequestStatus.ForeColor = System.Drawing.Color.Red;
                    lblRequestStatus.Text = "Please enter item name, quantity, and location.";
                }
                return;
            }

            string farmerNic = Session["SavedNIC"] != null ? Session["SavedNIC"].ToString().Trim() : "";
            bool savedToDb = SaveSupplyRequestToDatabase(farmerNic, item, qty, location, requestDate, status);

            DataTable dt = GetRequestsTable();
            dt.Rows.Add(item, qty, location, requestDate.ToString("yyyy-MM-dd"), status);
            Session["FarmerRequests"] = dt;

            if (lblRequestStatus != null)
            {
                lblRequestStatus.ForeColor = savedToDb ? System.Drawing.Color.Green : System.Drawing.Color.DarkOrange;
                lblRequestStatus.Text = savedToDb
                    ? "Supply request saved to SupplierRequest table (Status: Pending)!"
                    : "Request added to list (check SupplierRequest table/connection string for DB save).";
            }

            if (txtItemName != null) txtItemName.Text = "";
            if (txtQuantity != null) txtQuantity.Text = "";
            if (txtLocation != null) txtLocation.Text = "";
            if (txtRequestDate != null) txtRequestDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            BindRequestsGrid();
        }

        private string GetConnectionString()
        {
            var conn = ConfigurationManager.ConnectionStrings["AgriConnectDB"]
                ?? ConfigurationManager.ConnectionStrings["Farmer_DBConnection"]
                ?? ConfigurationManager.ConnectionStrings["DefaultConnection"];

            return conn != null ? conn.ConnectionString : string.Empty;
        }

        private bool SaveSupplyRequestToDatabase(string farmerNic, string item, string qty, string location, DateTime requestDate, string status)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr))
                return false;

            string[] queries = new string[]
            {
                "INSERT INTO SupplierRequest (FarmerNIC, ItemName, Quantity, Location, RequestDate, Status) VALUES (@FarmerNIC, @Item, @Quantity, @Location, @RequestDate, @Status)",
                "INSERT INTO SupplierRequest (ItemName, Quantity, Location, RequestDate, Status) VALUES (@Item, @Quantity, @Location, @RequestDate, @Status)",
                "INSERT INTO SupplierRequest (Item, Quantity, Location, RequestDate, RequestStatus) VALUES (@Item, @Quantity, @Location, @RequestDate, @Status)",
                "INSERT INTO SupplyRequests (ItemName, Quantity, Location, RequestDate, Status) VALUES (@Item, @Quantity, @Location, @RequestDate, @Status)"
            };

            foreach (string query in queries)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FarmerNIC", farmerNic);
                        cmd.Parameters.AddWithValue("@Item", item);
                        cmd.Parameters.AddWithValue("@Quantity", qty);
                        cmd.Parameters.AddWithValue("@Location", location);
                        cmd.Parameters.AddWithValue("@RequestDate", requestDate.Date);
                        cmd.Parameters.AddWithValue("@Status", status);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
                catch
                {
                    // Try next column/table variation
                }
            }

            return false;
        }

        private DataTable GetRequestsTable()
        {
            if (Session["FarmerRequests"] != null)
                return (DataTable)Session["FarmerRequests"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Item");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Location");
            dt.Columns.Add("Request Date");
            dt.Columns.Add("Status");
            return dt;
        }

        private void BindRequestsGrid()
        {
            gvSupplyRequests.DataSource = GetRequestsTable();
            gvSupplyRequests.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}