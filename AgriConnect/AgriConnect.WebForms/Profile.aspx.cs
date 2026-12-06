using System;
using System.Collections.Generic;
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
        // Set to true when backend APIs are running
        private const bool UseApi = false;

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
                if (UseApi)
                {
                    RegisterAsyncTask(new PageAsyncTask(LoadProfileAsync));
                }
                else
                {
                    LoadSampleProfileByRole();
                }
            }
        }

        private string GetCurrentRole()
        {
            if (Session["Role"] != null && !string.IsNullOrWhiteSpace(Session["Role"].ToString()))
                return Session["Role"].ToString();

            if (Session["SavedRole"] != null && !string.IsNullOrWhiteSpace(Session["SavedRole"].ToString()))
                return Session["SavedRole"].ToString();

            return "Farmer"; // Default preview role
        }

        private string GetCurrentNIC()
        {
            if (Session["NIC"] != null && !string.IsNullOrWhiteSpace(Session["NIC"].ToString()))
                return Session["NIC"].ToString();

            if (Session["SavedNIC"] != null && !string.IsNullOrWhiteSpace(Session["SavedNIC"].ToString()))
                return Session["SavedNIC"].ToString();

            return "200012345678";
        }

        private void LoadSampleProfileByRole()
        {
            string role = GetCurrentRole();
            string nic = GetCurrentNIC();

            txtRole.Text = role;
            txtNIC.Text = nic;
            pnlCategory.Visible = role.Equals("Supplier", StringComparison.OrdinalIgnoreCase);
            lblProfileMessage.Text = string.Empty;

            switch (role.Trim().ToLower())
            {
                case "supplier":
                    txtID.Text = Session["SavedID"] != null ? Session["SavedID"].ToString() : "3001";
                    txtFullName.Text = Session["SavedName"] != null ? Session["SavedName"].ToString() : "GreenSeed Supplies";
                    txtPhoneNo.Text = Session["SavedPhone"] != null ? Session["SavedPhone"].ToString() : "0759988776";
                    txtCategory.Text = "Fertilizer & Seeds";
                    break;

                case "officer":
                    txtID.Text = Session["SavedID"] != null ? Session["SavedID"].ToString() : "2001";
                    txtFullName.Text = Session["SavedName"] != null ? Session["SavedName"].ToString() : "Sample Officer";
                    txtPhoneNo.Text = Session["SavedPhone"] != null ? Session["SavedPhone"].ToString() : "0705544332";
                    break;

                case "admin":
                    txtID.Text = Session["SavedID"] != null ? Session["SavedID"].ToString() : "4001";
                    txtFullName.Text = Session["SavedName"] != null ? Session["SavedName"].ToString() : "System Administrator";
                    txtPhoneNo.Text = Session["SavedPhone"] != null ? Session["SavedPhone"].ToString() : "0711122334";
                    break;

                default: // Farmer
                    txtRole.Text = "Farmer";
                    txtID.Text = Session["SavedID"] != null ? Session["SavedID"].ToString() : "1001";
                    txtFullName.Text = Session["SavedName"] != null ? Session["SavedName"].ToString() : "Sample Farmer";
                    txtPhoneNo.Text = Session["SavedPhone"] != null ? Session["SavedPhone"].ToString() : "0771234567";
                    break;
            }
        }

        private async Task LoadProfileAsync()
        {
            string nic = GetCurrentNIC();
            string role = GetCurrentRole();

            txtRole.Text = role;
            pnlCategory.Visible = role.Equals("Supplier", StringComparison.OrdinalIgnoreCase);

            try
            {
                string url = "";

                switch (role)
                {
                    case "Farmer":
                        url = "https://localhost:7184/api/Farmer/GetFarmerDetails";
                        break;

                    case "Supplier":
                        url = "https://localhost:7037/api/Supplier/GetSupplierDetails";
                        break;

                    case "Officer":
                        url = "https://localhost:7227/api/Officer/GetOfficerDetails";
                        break;

                    case "Admin":
                        url = "https://localhost:7007/api/Admin/GetAdminDetails";
                        break;

                    default:
                        ShowMessage("Invalid user role.", true);
                        return;
                }

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    ShowMessage("Unable to load profile details.", true);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();

                switch (role)
                {
                    case "Farmer":
                        {
                            var users = JsonConvert.DeserializeObject<List<FarmerData>>(json);
                            var user = users.FirstOrDefault(x => x.FarmerNIC == nic);
                            if (user == null) break;

                            txtID.Text = user.FarmerID.ToString();
                            txtNIC.Text = user.FarmerNIC;
                            txtFullName.Text = user.Farmername;
                            txtPhoneNo.Text = user.FarmerPhoneNo;
                            return;
                        }

                    case "Supplier":
                        {
                            var users = JsonConvert.DeserializeObject<List<SupplierData>>(json);
                            var user = users.FirstOrDefault(x => x.SupplierNIC == nic);
                            if (user == null) break;

                            txtID.Text = user.SupplierID.ToString();
                            txtNIC.Text = user.SupplierNIC;
                            txtFullName.Text = user.SupplierName;
                            txtPhoneNo.Text = user.SupplierPhoneNo;
                            txtCategory.Text = user.Category;
                            return;
                        }

                    case "Officer":
                        {
                            var users = JsonConvert.DeserializeObject<List<OfficerData>>(json);
                            var user = users.FirstOrDefault(x => x.OfficerNIC == nic);
                            if (user == null) break;

                            txtID.Text = user.OfficerID.ToString();
                            txtNIC.Text = user.OfficerNIC;
                            txtFullName.Text = user.OfficerName;
                            txtPhoneNo.Text = user.OfficerPhoneNo;
                            return;
                        }

                    case "Admin":
                        {
                            var users = JsonConvert.DeserializeObject<List<AdminData>>(json);
                            var user = users.FirstOrDefault(x => x.AdminNIC == nic);
                            if (user == null) break;

                            txtID.Text = user.AdminID.ToString();
                            txtNIC.Text = user.AdminNIC;
                            txtFullName.Text = user.AdminName;
                            txtPhoneNo.Text = user.AdminPhoneNo;
                            return;
                        }
                }

                ShowMessage("Profile details not found.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading profile: " + Server.HtmlEncode(ex.Message), true);
            }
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

            if (!int.TryParse(txtID.Text, out userID))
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

            if (!UseApi)
            {
                Session["SavedName"] = txtFullName.Text.Trim();
                Session["SavedPhone"] = txtPhoneNo.Text.Trim();
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                ShowMessage("UI Preview: " + role + " profile updated successfully!", false);
                return;
            }

            if (role != "Farmer" && string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please enter a new password to update your profile.", true);
                return;
            }

            object updateData = null;
            string url = "";

            switch (role)
            {
                case "Farmer":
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

                case "Supplier":
                    url = "https://localhost:7037/api/Supplier/UpdateSupplier";
                    updateData = new
                    {
                        SupplierID = userID,
                        SupplierNIC = txtNIC.Text.Trim(),
                        SupplierName = txtFullName.Text.Trim(),
                        SupplierPhoneNo = txtPhoneNo.Text.Trim(),
                        Category = txtCategory.Text.Trim(),
                        SupplierPassword = password
                    };
                    break;

                case "Officer":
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

                case "Admin":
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
                        message.IndexOf("successfully", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        txtNewPassword.Text = "";
                        txtConfirmPassword.Text = "";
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