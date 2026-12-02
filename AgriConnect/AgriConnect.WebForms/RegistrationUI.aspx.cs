using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class Rejistation_UI : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string selectedRole = ddlUserRole.SelectedValue; // Match your DropDownList
            string apiUrl = "";

            // 1. Select the API endpoint based on the chosen role
            switch (selectedRole)
            {
                case "Farmer":
                    apiUrl = "https://localhost:7001/api/Farmer/AddFarmer"; 
                    break;
                case "Officer":
                    apiUrl = "https://localhost:7002/api/Officer/AddOfficer"; 
                    break;
                case "Supplier":
                    apiUrl = "https://localhost:7003/api/Supplier/AddSupplier"; 
                    break;
                case "Administrator":
                    apiUrl = "https://localhost:7004/api/Admin/AddAdmin"; 
                    break;
                default:
                    return;
            }

            // 2. Create the payload
            var registrationData = new
            {
                FullName = txtFullName.Text.Trim(),
                NIC = txtNIC.Text.Trim(),
                PhoneNo = txtPhoneNumber.Text.Trim(),
                Password = txtPassword.Text
            };

            string jsonPayload = JsonConvert.SerializeObject(registrationData);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            // 3. Send the POST request to the selected API
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        // Redirect to Login.aspx or show success alert
                        Response.Redirect("Login.aspx");
                    }
                    else
                    {
                        string errorMsg = await response.Content.ReadAsStringAsync();
                        // Display errorMsg on a Label
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }


            // Keeping the user input in session variables to pre-fill the login form
            Session["SavedNIC"] = txtNIC.Text.Trim();
            Session["SavedPassword"] = txtPassword.Text;
            Session["SavedRole"] = ddlUserRole.SelectedValue;

            // redirect to Login.aspx after successful registration
            Response.Redirect("Login.aspx");
        }

        protected void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}