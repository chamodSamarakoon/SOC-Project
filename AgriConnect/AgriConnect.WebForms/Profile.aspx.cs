using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class Profile : System.Web.UI.Page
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
            public string Category { get; set; }
        }

        private class OfficerData
        {
            public int OfficerID { get; set; }
            public string OfficerNIC { get; set; }
            public string OfficerName { get; set; }
            public string OfficerPhoneNo { get; set; }
        }

        private class AdminData
        {
            public int AdminID { get; set; }
            public string AdminNIC { get; set; }
            public string AdminName { get; set; }
            public string AdminPhoneNo { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadProfileAsync));
            }
        }

        private string GetCurrentRole()
        {
            if (Session["Role"] != null && !string.IsNullOrWhiteSpace(Session["Role"].ToString()))
                return Session["Role"].ToString().Trim();

            if (Session["SavedRole"] != null && !string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
                return Session["SavedRole"].ToString().Trim();

            return "Farmer";
        }

        private string GetCurrentNIC()
        {
            if (Session["NIC"] != null && !string.IsNullOrWhiteSpace(Session["NIC"].ToString()))
                return Session["NIC"].ToString().Trim();

            if (Session["SavedNIC"] != null && !string.IsNullOrWhiteSpace(Session["SavedNIC"].ToString()))
                return Session["SavedNIC"].ToString().Trim();

            return string.Empty;
        }

        private string GetConnectionString()
        {
            var conn = ConfigurationManager.ConnectionStrings["AgriConnectDB"]
                ?? ConfigurationManager.ConnectionStrings["Farmer_DBConnection"]
                ?? ConfigurationManager.ConnectionStrings["DefaultConnection"];

            return conn != null ? conn.ConnectionString : string.Empty;
        }

        private async Task LoadProfileAsync()
        {
            string nic = GetCurrentNIC();
            string role = GetCurrentRole();

            txtRole.Text = role;
            txtNIC.Text = nic;
            lblProfileMessage.Text = string.Empty;

            bool loadedFromApi = await TryLoadFromApiAsync(role, nic);
            if (loadedFromApi)
                return;

            bool loadedFromDb = TryLoadFromDatabase(role, nic);
            if (loadedFromDb)
                return;

            if (string.IsNullOrWhiteSpace(nic))
            {
                ShowMessage("No logged-in user NIC found in session.", true);
            }
            else
            {
                ShowMessage("Profile record not found in API or database.", true);
            }
        }

        private async Task<bool> TryLoadFromApiAsync(string role, string nic)
        {
            if (string.IsNullOrWhiteSpace(nic))
                return false;

            try
            {
                string url = string.Empty;

                switch (role.ToLower())
                {
                    case "farmer":
                        url = "https://localhost:7184/api/Farmer/GetFarmerDetails";
                        break;

                    case "supplier":
                        url = "https://localhost:7032/api/Supplier/GetSupplierDetails";
                        break;

                    case "officer":
                        url = "https://localhost:7227/api/Officer/GetOfficerDetails";
                        break;

                    case "admin":
                        url = "https://localhost:7007/api/Admin/GetAdminDetails";
                        break;

                    default:
                        return false;
                }

                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return false;

                string json = await response.Content.ReadAsStringAsync();

                switch (role.ToLower())
                {
                    case "farmer":
                        {
                            var users = JsonConvert.DeserializeObject<List<FarmerData>>(json);
                            var user = users?.FirstOrDefault(x => string.Equals(x.FarmerNIC?.Trim(), nic, StringComparison.OrdinalIgnoreCase));
                            if (user == null) return false;

                            txtID.Text = user.FarmerID.ToString();
                            txtNIC.Text = user.FarmerNIC;
                            txtFullName.Text = user.Farmername;
                            txtPhoneNo.Text = user.FarmerPhoneNo;
                            return true;
                        }

                    case "supplier":
                        {
                            var users = JsonConvert.DeserializeObject<List<SupplierData>>(json);
                            var user = users?.FirstOrDefault(x => string.Equals(x.SupplierNIC?.Trim(), nic, StringComparison.OrdinalIgnoreCase));
                            if (user == null) return false;

                            txtID.Text = user.SupplierID.ToString();
                            txtNIC.Text = user.SupplierNIC;
                            txtFullName.Text = user.SupplierName;
                            txtPhoneNo.Text = user.SupplierPhoneNo;
                            return true;
                        }

                    case "officer":
                        {
                            var users = JsonConvert.DeserializeObject<List<OfficerData>>(json);
                            var user = users?.FirstOrDefault(x => string.Equals(x.OfficerNIC?.Trim(), nic, StringComparison.OrdinalIgnoreCase));
                            if (user == null) return false;

                            txtID.Text = user.OfficerID.ToString();
                            txtNIC.Text = user.OfficerNIC;
                            txtFullName.Text = user.OfficerName;
                            txtPhoneNo.Text = user.OfficerPhoneNo;
                            return true;
                        }

                    case "admin":
                        {
                            var users = JsonConvert.DeserializeObject<List<AdminData>>(json);
                            var user = users?.FirstOrDefault(x => string.Equals(x.AdminNIC?.Trim(), nic, StringComparison.OrdinalIgnoreCase));
                            if (user == null) return false;

                            txtID.Text = user.AdminID.ToString();
                            txtNIC.Text = user.AdminNIC;
                            txtFullName.Text = user.AdminName;
                            txtPhoneNo.Text = user.AdminPhoneNo;
                            return true;
                        }
                }
            }
            catch
            {
                // API unavailable -> fallback to database
            }

            return false;
        }

        private bool TryLoadFromDatabase(string role, string nic)
        {
            string connStr = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(nic))
                return false;

            string query = string.Empty;

            switch (role.ToLower())
            {
                case "farmer":
                    query = "SELECT TOP 1 FarmerID AS ID, FarmerNIC AS NIC, Farmername AS FullName, FarmerPhoneNo AS PhoneNo FROM Farmers WHERE FarmerNIC = @NIC";
                    break;

                case "supplier":
                    query = "SELECT TOP 1 SupplierID AS ID, SupplierNIC AS NIC, SupplierName AS FullName, SupplierPhoneNo AS PhoneNo FROM Suppliers WHERE SupplierNIC = @NIC";
                    break;

                case "officer":
                    query = "SELECT TOP 1 OfficerID AS ID, OfficerNIC AS NIC, OfficerName AS FullName, OfficerPhoneNo AS PhoneNo FROM Officers WHERE OfficerNIC = @NIC";
                    break;

                case "admin":
                    query = "SELECT TOP 1 AdminID AS ID, AdminNIC AS NIC, AdminName AS FullName, AdminPhoneNo AS PhoneNo FROM Admins WHERE AdminNIC = @NIC";
                    break;

                default:
                    return false;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtID.Text = reader["ID"]?.ToString() ?? string.Empty;
                            txtNIC.Text = reader["NIC"]?.ToString() ?? nic;
                            txtFullName.Text = reader["FullName"]?.ToString() ?? string.Empty;
                            txtPhoneNo.Text = reader["PhoneNo"]?.ToString() ?? string.Empty;
                            return true;
                        }
                    }
                }
            }
            catch
            {
                // Table/column names might differ in DB
            }

            return false;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(UpdateProfileAsync));
        }

        protected void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            string role = GetCurrentRole().Trim();
            string dashboardUrl;

            switch (role.ToLower())
            {
                case "admin":
                    dashboardUrl = "AdminDashboard.aspx";
                    break;

                case "supplier":
                    dashboardUrl = "SuplierDashboard.aspx";
                    break;

                case "officer":
                    dashboardUrl = "OfficerDashborad.aspx";
                    break;

                case "farmer":
                    dashboardUrl = "FarmerDashbord.aspx";
                    break;

                default:
                    dashboardUrl = "Login.aspx";
                    break;
            }

            Response.Redirect(dashboardUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private async Task UpdateProfileAsync()
        {
            await Task.Yield();

            string role = GetCurrentRole();
            int userID;

            if (!int.TryParse(txtID.Text.Trim(), out userID))
            {
                ShowMessage("Invalid User ID.", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhoneNo.Text))
            {
                ShowMessage("Full Name and Phone Number are required.", true);
                return;
            }

            string password = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.", true);
                return;
            }

            if (!string.Equals(role, "Farmer", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please enter a new password to update your profile.", true);
                return;
            }

            object updateData = null;
            string url = string.Empty;

            switch (role.ToLower())
            {
                case "farmer":
                    url = "https://localhost:7184/api/Farmer/UpdateFarmer";
                    updateData = new
                    {
                        FarmerID = userID,
                        FarmerNIC = txtNIC.Text.Trim(),
                        Farmername = txtFullName.Text.Trim(),
                        FarmerPhoneNo = txtPhoneNo.Text.Trim(),
                        FarmerPassword = password
                    };
                    break;

                case "supplier":
                    url = "https://localhost:7032/api/Supplier/UpdateSupplier";
                    updateData = new
                    {
                        SupplierID = userID,
                        SupplierNIC = txtNIC.Text.Trim(),
                        SupplierName = txtFullName.Text.Trim(),
                        SupplierPhoneNo = txtPhoneNo.Text.Trim(),
                        SupplierPassword = password
                    };
                    break;

                case "officer":
                    url = "https://localhost:7227/api/Officer/UpdateOfficer";
                    updateData = new
                    {
                        OfficerID = userID,
                        OfficerNIC = txtNIC.Text.Trim(),
                        OfficerName = txtFullName.Text.Trim(),
                        OfficerPhoneNo = txtPhoneNo.Text.Trim(),
                        OfficerPassword = password
                    };
                    break;

                case "admin":
                    url = "https://localhost:7007/api/Admin/UpdateAdmin";
                    updateData = new
                    {
                        AdminID = userID,
                        AdminNIC = txtNIC.Text.Trim(),
                        AdminName = txtFullName.Text.Trim(),
                        AdminPhoneNo = txtPhoneNo.Text.Trim(),
                        AdminPassword = password
                    };
                    break;

                default:
                    ShowMessage("Invalid user role.", true);
                    return;
            }

            try
            {
                string json = JsonConvert.SerializeObject(updateData);

                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    string result = await response.Content.ReadAsStringAsync();
                    string message = result;

                    try
                    {
                        message = JsonConvert.DeserializeObject<string>(result);
                    }
                    catch
                    {
                    }

                    if (response.IsSuccessStatusCode &&
                        !string.IsNullOrEmpty(message) &&
                        message.IndexOf("successfully", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        txtNewPassword.Text = string.Empty;
                        txtConfirmPassword.Text = string.Empty;
                        ShowMessage("Profile updated successfully!", false);
                    }
                    else
                    {
                        ShowMessage(message, true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Update Error: " + ex.Message, true);
            }
        }

        private void ShowMessage(string text, bool isError)
        {
            lblProfileMessage.ForeColor = isError
                ? System.Drawing.Color.Red
                : System.Drawing.Color.Green;
            lblProfileMessage.Text = Server.HtmlEncode(text);
        }
    }
}