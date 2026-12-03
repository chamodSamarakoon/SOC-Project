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
                txtRole.Text = "Farmer";
                txtID.Text = "1001";
                txtNIC.Text = "200012345678";
                txtFullName.Text = "Sample User";
                txtPhoneNo.Text = "0771234567";

                pnlCategory.Visible = false;
                lblProfileMessage.Text = "";
            }
        }

        private async Task LoadProfileAsync()
        {
            string nic = Session["SavedNIC"].ToString();
            string role = Session["SavedRole"].ToString();

            txtRole.Text = role;
            pnlCategory.Visible = (role == "Supplier");

            try
            {
                string url = "";

                switch (role)
                {
                    case "Farmer":
                        url = "https://localhost:7184/api/Farmer/GetFarmerDetails";
                        break;

                    case "Supplier":
                        url = "https://localhost:7032/api/Supplier/GetSupplierDetails";
                        break;

                    case "Officer":
                        url = "https://localhost:7227/api/Officer/GetOfficerDetails";
                        break;

                    case "Admin":
                        url = "https://localhost:7007/api/Admin/GetAdminDetails";
                        break;

                    default:
                        lblProfileMessage.Text = "Invalid user role.";
                        return;
                }

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    lblProfileMessage.Text = "Unable to load profile details.";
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

                lblProfileMessage.Text = "Profile details not found.";
            }
            catch (Exception ex)
            {
                lblProfileMessage.ForeColor =
                    System.Drawing.Color.Red;
                lblProfileMessage.Text =
                    "Error loading profile: " +
                    Server.HtmlEncode(ex.Message);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(
                new PageAsyncTask(UpdateProfileAsync));
        }

        private async Task UpdateProfileAsync()
        {
            string role = Session["SavedRole"]?.ToString();

            if (string.IsNullOrEmpty(role))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userID;

            if (!int.TryParse(txtID.Text, out userID))
            {
                ShowMessage("Invalid User ID.", true);
                return;
            }

            string password = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.", true);
                return;
            }

            // Existing Supplier, Officer and Admin Update methods
            // hash the supplied password unconditionally.
            // Therefore a new password is required for these roles.
            if (role != "Farmer" &&
                string.IsNullOrWhiteSpace(password))
            {
                ShowMessage(
                    "Please enter a new password to update your profile.",
                    true);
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
                    url = "https://localhost:7032/api/Supplier/UpdateSupplier";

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

                using (var content = new StringContent(
                    json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response =
                        await client.PutAsync(url, content);

                    string result =
                        await response.Content.ReadAsStringAsync();

                    string message = result;

                    try
                    {
                        message = JsonConvert.DeserializeObject<string>(result);
                    }
                    catch
                    {
                    }

                    if (response.IsSuccessStatusCode &&
                        message.IndexOf(
                            "successfully",
                            StringComparison.OrdinalIgnoreCase) >= 0)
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
                ShowMessage(
                    "Update Error: " + ex.Message, true);
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            lblProfileMessage.ForeColor = isError
                ? System.Drawing.Color.Red
                : System.Drawing.Color.Green;

            lblProfileMessage.Text = Server.HtmlEncode(message);
        }
    }
}