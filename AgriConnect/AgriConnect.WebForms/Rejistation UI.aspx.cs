using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class Rejistation_UI : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            // Register form eken ganna details 3 mathaka thiyagannawa
            Session["SavedEmail"] = txtEmail.Text.Trim();
            Session["SavedPassword"] = txtPassword.Text;
            Session["SavedRole"] = ddlUserRole.SelectedValue;

            // Register una gaman Login page ekata yawanawa
            Response.Redirect("Login.aspx");
        }
    }
}