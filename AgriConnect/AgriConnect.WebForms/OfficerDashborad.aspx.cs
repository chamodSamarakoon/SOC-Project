using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Net.Http;
using System.Web.UI.WebControls;
namespace AgriConnect.WebForms
{
    public partial class OfficerDashboard : System.Web.UI.Page
    {
        // Change this to your actual Officer API URL
        private const string API_BASE_URL =
            "https://localhost:7001/api/Officer/";

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["SavedNIC"] == null)
            //{
            //    Response.Redirect("Login.aspx");
            //    return;
            //}

            //if (!IsPostBack)
            //{
            //    LoadOfficerDetails();
            //}
        }

        // GET - Load Officer Details
        private void LoadOfficerDetails()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = API_BASE_URL + "GetOfficerDetails";

                    HttpResponseMessage response =
                        client.GetAsync(url).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string json =
                            response.Content.ReadAsStringAsync().Result;

                        JavaScriptSerializer serializer =
                            new JavaScriptSerializer();

                        List<OfficerData> officers =
                            serializer.Deserialize<List<OfficerData>>(json);

                        OfficerData officer = officers.Find(
                            x => x.OfficerNIC ==
                            Session["SavedNIC"].ToString()
                        );

                        if (officer != null)
                        {
                            lblOfficerID.Text =
                                officer.OfficerID.ToString();

                            txtOfficerName.Text =
                                officer.OfficerName;

                            txtOfficerNIC.Text =
                                officer.OfficerNIC;

                            txtOfficerPhone.Text =
                                officer.OfficerPhoneNo;
                        }
                        else
                        {
                            lblOfficerMessage.Text =
                                "Officer details not found.";
                        }
                    }
                    else
                    {
                        lblOfficerMessage.Text =
                            "Unable to load Officer details.";
                    }
                }
            }
            catch (Exception)
            {
                lblOfficerMessage.Text =
                    "API connection failed. Please check API URL.";
            }
        }

        // PUT - Update Officer Details
        protected void btnUpdateOfficer_Click(object sender, EventArgs e)
        {
            try
            {
                OfficerUpdateData officer =
                    new OfficerUpdateData();

                officer.OfficerID =
                    Convert.ToInt32(lblOfficerID.Text);

                officer.OfficerNIC =
                    txtOfficerNIC.Text.Trim();

                officer.OfficerName =
                    txtOfficerName.Text.Trim();

                officer.OfficerPhoneNo =
                    txtOfficerPhone.Text.Trim();

                officer.OfficerPassword =
                    string.IsNullOrWhiteSpace(txtOfficerPassword.Text)
                    ? null
                    : txtOfficerPassword.Text;

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                string json = serializer.Serialize(officer);

                using (HttpClient client = new HttpClient())
                {
                    StringContent content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );

                    HttpResponseMessage response =
                        client.PutAsync(
                            API_BASE_URL + "UpdateOfficer",
                            content
                        ).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        Session["SavedNIC"] = officer.OfficerNIC;

                        txtOfficerPassword.Text = "";

                        lblOfficerMessage.Text =
                            "Officer details updated successfully!";

                        lblOfficerMessage.ForeColor =
                            System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblOfficerMessage.Text =
                            "Officer update failed.";

                        lblOfficerMessage.ForeColor =
                            System.Drawing.Color.Red;
                    }
                }
            }
            catch (Exception)
            {
                lblOfficerMessage.Text =
                    "Please check Officer details and API connection.";

                lblOfficerMessage.ForeColor =
                    System.Drawing.Color.Red;
            }
        }

        // Logout
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }

        // Officer Details Class
        public class OfficerData
        {
            public int OfficerID { get; set; }

            public string OfficerNIC { get; set; }

            public string OfficerName { get; set; }

            public string OfficerPhoneNo { get; set; }
        }

        // Officer Update Class
        public class OfficerUpdateData
        {
            public int OfficerID { get; set; }

            public string OfficerNIC { get; set; }

            public string OfficerName { get; set; }

            public string OfficerPhoneNo { get; set; }

            public string OfficerPassword { get; set; }
        }
    }
}