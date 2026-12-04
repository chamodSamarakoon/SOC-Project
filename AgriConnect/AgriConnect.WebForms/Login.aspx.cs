using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace AgriConnect.WebForms
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblLoginMessage.Text = string.Empty;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblLoginMessage.Text = string.Empty;

            Page.Validate();
            if (!Page.IsValid)
                return;

            string nic = txtLoginNIC.Text.Trim();
            string selectedRole = ddlUserRole.SelectedValue.Trim();
            string password = txtLoginPassword.Text;

            // 1. Input Validation
            if (string.IsNullOrWhiteSpace(nic))
            {
                lblLoginMessage.Text = "Please enter your NIC.";
                return;
            }

            if (!Regex.IsMatch(nic, @"^([0-9]{9}[vVxX]|[0-9]{12})$"))
            {
                lblLoginMessage.Text = "Please enter a valid NIC (e.g., 123456789V or 200012345678).";
                return;
            }

            if (string.IsNullOrEmpty(selectedRole) || selectedRole == "Select Your Role")
            {
                lblLoginMessage.Text = "Please select a valid user role.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                lblLoginMessage.Text = "Please enter your password.";
                return;
            }

            // 2. Role eka anuwa adala Database Table eka thoragannawa
            string query = string.Empty;

            switch (selectedRole)
            {
                case "Farmer":
                    query = @"SELECT TOP 1 FarmerID AS UserID, FarmerNIC AS NIC, Farmername AS FullName
                              FROM Farmers
                              WHERE FarmerNIC = @NIC AND FarmerPassword = @Password";
                    break;

                case "Supplier":
                    query = @"SELECT TOP 1 SupplierID AS UserID, SupplierNIC AS NIC, SupplierName AS FullName
                              FROM Suppliers
                              WHERE SupplierNIC = @NIC AND SupplierPassword = @Password";
                    break;

                case "Admin":
                    query = @"SELECT TOP 1 AdminID AS UserID, AdminNIC AS NIC, AdminName AS FullName
                              FROM Admins
                              WHERE AdminNIC = @NIC AND AdminPassword = @Password";
                    break;

                case "Officer":
                    query = @"SELECT TOP 1 OfficerID AS UserID, OfficerNIC AS NIC, OfficerName AS FullName
                              FROM Officers
                              WHERE OfficerNIC = @NIC AND OfficerPassword = @Password";
                    break;

                default:
                    lblLoginMessage.Text = "Invalid user role selected.";
                    return;
            }

            // 3. Database Connection & Verification
            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["AgriConnectConn"];
                if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    lblLoginMessage.Text = "Database connection is not configured yet.";
                    return;
                }

                string connString = connSetting.ConnectionString;

                using (SqlConnection conn = new SqlConnection(connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@NIC", SqlDbType.VarChar, 20).Value = nic;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string userId = reader["UserID"].ToString();
                            string fullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : nic;

                            Session["UserID"] = userId;
                            Session["SavedID"] = userId;
                            Session["NIC"] = nic;
                            Session["SavedNIC"] = nic;
                            Session["Role"] = selectedRole;
                            Session["SavedRole"] = selectedRole;
                            Session["FullName"] = fullName;
                            Session["SavedName"] = fullName;

                            RedirectByRole(selectedRole);
                        }
                        else
                        {
                            lblLoginMessage.Text = "Invalid NIC, Role, or Password.";
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblLoginMessage.Text = "Database connection error. Please try again.";
            }
        }

        private void RedirectByRole(string role)
        {
            switch (role)
            {
                case "Admin":
                    Response.Redirect("~/AdminDashboard.aspx", false);
                    break;
                case "Farmer":
                    Response.Redirect("~/FarmerDashbord.aspx", false);
                    break;
                case "Officer":
                    Response.Redirect("~/OfficerDashborad.aspx", false);
                    break;
                case "Supplier":
                    Response.Redirect("~/SuplierDashboard.aspx", false);
                    break;
                default:
                    lblLoginMessage.Text = "Dashboard not configured for this role.";
                    break;
            }

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}