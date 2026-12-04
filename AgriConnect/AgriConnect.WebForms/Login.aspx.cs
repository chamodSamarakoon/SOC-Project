using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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
            if (!Page.IsValid)
                return;

            string nic = txtLoginNIC.Text.Trim();
            string selectedRole = ddlUserRole.SelectedValue.Trim();
            string password = txtLoginPassword.Text;

            if (string.IsNullOrEmpty(selectedRole))
            {
                lblLoginMessage.Text = "Please select a valid user role.";
                return;
            }

            // TODO: Backend developer will add Database / API check here later.
            Session["NIC"] = nic;
            Session["Role"] = selectedRole;

            RedirectByRole(selectedRole);
        }

        private void RedirectByRole(string role)
        {
            switch (role.Trim().ToLower())
            {
                case "admin":
                    Response.Redirect("~/AdminDashboard.aspx", false);
                    break;
                case "farmer":
                    Response.Redirect("~/FarmerDashbord.aspx", false);
                    break;
                case "officer":
                    Response.Redirect("~/OfficerDashborad.aspx", false);
                    break;
                case "supplier":
                case "suplier":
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