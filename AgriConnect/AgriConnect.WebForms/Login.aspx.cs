using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;

namespace AgriConnect.WebForms
{
    public partial class Login : System.Web.UI.Page
    {
        private static readonly HttpClient httpClient = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (!IsPostBack)
            {
                lblLoginMessage.Text = string.Empty;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblLoginMessage.Text = string.Empty;

            Page.Validate("LoginGroup");
            if (!Page.IsValid)
                return;

            RegisterAsyncTask(new PageAsyncTask(LoginUserAsync));
        }

        protected void btnLoginAsBuyer_Click(object sender, EventArgs e)
        {
            LaunchDesktopForm("croplisting");
        }

        private void LaunchDesktopForm(string formArgument)
        {
            try
            {
                string targetFile = ResolveDesktopTargetPath();

                if (string.IsNullOrEmpty(targetFile))
                {
                    lblLoginMessage.Text = "AgriConnect.Desktop build output was not found. Please rebuild AgriConnect.Desktop.";
                    return;
                }

                ProcessStartInfo startInfo;

                if (targetFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = targetFile,
                        Arguments = formArgument,
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = true
                    };
                }
                else
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = "dotnet",
                        Arguments = $"\"{targetFile}\" {formArgument}",
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                }

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                lblLoginMessage.Text = "Error opening Desktop form: " + Server.HtmlEncode(ex.Message);
            }
        }

        private string ResolveDesktopTargetPath()
        {
            DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~"));

            for (int level = 0; level < 5 && dir != null; level++)
            {
                string desktopBin = Path.Combine(dir.FullName, "AgriConnect.Desktop", "bin");
                if (Directory.Exists(desktopBin))
                {
                    string[] exeMatches = Directory.GetFiles(desktopBin, "AgriConnect.Desktop.exe", SearchOption.AllDirectories);
                    if (exeMatches.Length > 0)
                    {
                        return exeMatches[0];
                    }

                    string[] dllMatches = Directory.GetFiles(desktopBin, "AgriConnect.Desktop.dll", SearchOption.AllDirectories);
                    foreach (string dll in dllMatches)
                    {
                        if (!dll.Contains(@"\ref\"))
                        {
                            return dll;
                        }
                    }
                }

                dir = dir.Parent;
            }

            return null;
        }

        private async Task LoginUserAsync()
        {
            string nic = txtLoginNIC.Text.Trim();
            string role = ddlUserRole.SelectedValue.Trim();
            string password = txtLoginPassword.Text;

            string apiUrl = "";
            string dashboardUrl = "";
            object loginData = null;

            switch (role)
            {
                case "Farmer":
                    apiUrl = "https://localhost:7184/api/Farmer/GetFarmerDetails";
                    dashboardUrl = "~/FarmerDashbord.aspx";
                    loginData = new
                    {
                        FarmerNIC = nic,
                        FarmerPassword = password
                    };
                    break;

                case "Supplier":
                    apiUrl = "https://localhost:7032/api/Supplier/GetSupplierDetails";
                    dashboardUrl = "~/SuplierDashboard.aspx";
                    loginData = new
                    {
                        SupplierNIC = nic,
                        SupplierPassword = password
                    };
                    break;

                case "Officer":
                    apiUrl = "https://localhost:7227/api/Officer/GetOfficerDetails";
                    dashboardUrl = "~/OfficerDashborad.aspx";
                    loginData = new
                    {
                        OfficerNIC = nic,
                        OfficerPassword = password
                    };
                    break;

                case "Admin":
                    apiUrl = "https://localhost:7007/api/Admin/GetAdminDetails";
                    dashboardUrl = "~/AdminDashboard.aspx";
                    loginData = new
                    {
                        AdminNIC = nic,
                        AdminPassword = password
                    };
                    break;

                default:
                    lblLoginMessage.Text = "Please select a valid user role.";
                    return;
            }

            try
            {
                string jsonPayload = JsonConvert.SerializeObject(loginData);

                using (var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json"))
                using (HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content))
                {
                    string responseText = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        Session["SavedNIC"] = nic;
                        Session["SavedRole"] = role;

                        Response.Redirect(dashboardUrl, false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                    else
                    {
                        string apiMessage = responseText;
                        try
                        {
                            apiMessage = JsonConvert.DeserializeObject<string>(responseText);
                        }
                        catch { }

                        lblLoginMessage.Text = string.IsNullOrWhiteSpace(apiMessage)
                            ? "Invalid NIC, Role, or Password."
                            : Server.HtmlEncode(apiMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                lblLoginMessage.Text = "Login Error: " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}