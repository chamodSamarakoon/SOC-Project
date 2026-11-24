using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string email = txtLoginEmail.Text.Trim();
            string password = txtLoginPassword.Text;

            // Kalin register unu details ekka check karanawa
            if (Session["SavedEmail"] != null &&
                email == Session["SavedEmail"].ToString() &&
                password == Session["SavedPassword"].ToString())
            {
                string role = Session["SavedRole"].ToString();

                if (role == "Farmer")
                    Response.Redirect("FarmerDashbord.aspx");
                else if (role == "Supplier")
                    Response.Redirect("SuplierDashboard.aspx");
                else if (role == "Officer")
                    Response.Redirect("OfficerDashboard.aspx");
            }
            else
            {
                lblLoginMessage.ForeColor = System.Drawing.Color.Red;
                lblLoginMessage.Text = "Email or Password is wrong! Please register first.";
            }
        }
    }
}