using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class Rejistation_UI : System.Web.UI.Page
    {
        private static readonly HttpClient httpClient = new HttpClient();

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Page.Validate("RegisterGroup");

            if (!Page.IsValid)
                return;

            RegisterAsyncTask(new PageAsyncTask(RegisterUserAsync));
        }

        private async Task RegisterUserAsync()
        {
            int userID;

            if (!int.TryParse(txtID.Text.Trim(), out userID) || userID <= 0)
            {
                lblMessage.Text = "Please enter a valid ID.";
                return;
            }

            string role = ddlUserRole.SelectedValue;
            string name = txtFullName.Text.Trim();
            string nic = txtNIC.Text.Trim();
            string phone = txtPhoneNo.Text.Trim();
            string password = txtPassword.Text;

            string apiUrl = "";
            object registrationData = null;

            switch (role)
            {
                case "Farmer":

                    apiUrl = "https://localhost:7184/api/Farmer/AddFarmer";

                    registrationData = new
                    {
                        FarmerID = userID,
                        FarmerNIC = nic,
                        Farmername = name,
                        FarmerPhoneNo = phone,
                        FarmerPassword = password
                    };

                    break;

                case "Officer":

                    apiUrl = "https://localhost:7227/api/Officer/AddOfficer";

                    registrationData = new
                    {
                        OfficerID = userID,
                        OfficerNIC = nic,
                        OfficerName = name,
                        OfficerPhoneNo = phone,
                        OfficerPassword = password
                    };

                    break;

                case "Supplier":

                    apiUrl = "https://localhost:7032/api/Supplier/AddSupplier";

                    registrationData = new
                    {
                        SupplierID = userID,
                        SupplierName = name,
                        SupplierNIC = nic,
                        SupplierPhoneNo = phone,
                        Category = (string)null,
                        SupplierPassword = password
                    };

                    break;

                case "Admin":

                    apiUrl = "https://localhost:7007/api/Admin/AddAdmin";

                    registrationData = new
                    {
                        AdminID = userID,
                        AdminNIC = nic,
                        AdminName = name,
                        AdminPhoneNo = phone,
                        AdminPassword = password
                    };

                    break;

                default:

                    lblMessage.Text = "Please select a valid role.";
                    return;
            }

            try
            {
                string jsonPayload =
                    JsonConvert.SerializeObject(registrationData);

                using (var content = new StringContent(
                    jsonPayload, Encoding.UTF8, "application/json"))
                {
                    using (HttpResponseMessage response =
                        await httpClient.PostAsync(apiUrl, content))
                    {
                        string responseText =
                            await response.Content.ReadAsStringAsync();

                        string apiMessage = responseText;

                        try
                        {
                            apiMessage =
                                JsonConvert.DeserializeObject<string>(responseText);
                        }
                        catch
                        {
                            // Keep original response text.
                        }

                        if (response.IsSuccessStatusCode &&
                            apiMessage.IndexOf(
                                "successfully",
                                StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            Session["SavedID"] = userID;
                            Session["SavedNIC"] = nic;
                            Session["SavedRole"] = role;

                            Response.Redirect("Login.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                        }
                        else
                        {
                            lblMessage.Text =
                                Server.HtmlEncode(apiMessage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Registration Error: " +
                    Server.HtmlEncode(ex.Message);
            }
        }
    }
}