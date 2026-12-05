using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class OfficerDashboard : System.Web.UI.Page
    {
        // UI preview mode: set to true when OfficerAPI and FarmerAPI are running.
        private const bool UseApi = false;

        private const string OFFICER_API =
            "https://localhost:7227/api/Officer/";

        private const string FARMER_API =
            "https://localhost:7184/api/Farmer/";

        private static readonly HttpClient client =
            new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOfficerDetails();
                LoadFarmers();
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Officer";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // Load Officer Details
        private void LoadOfficerDetails()
        {
            if (!UseApi)
            {
                txtOfficerID.Text = Session["SavedID"] != null ? Session["SavedID"].ToString() : "2001";
                txtOfficerName.Text = Session["SavedName"] != null ? Session["SavedName"].ToString() : "Sample Officer";
                txtOfficerRole.Text = "Officer";
                lblOfficerMessage.Text = string.Empty;
                return;
            }

            try
            {
                string url = OFFICER_API + "GetOfficerDetails";
                HttpResponseMessage response = client.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    List<OfficerData> officers = serializer.Deserialize<List<OfficerData>>(json);

                    string savedNic = Session["SavedNIC"] != null ? Session["SavedNIC"].ToString() : string.Empty;
                    OfficerData officer = officers.FirstOrDefault(x => x.OfficerNIC == savedNic);

                    if (officer != null)
                    {
                        txtOfficerID.Text = officer.OfficerID.ToString();
                        txtOfficerName.Text = HttpUtility.HtmlDecode(officer.OfficerName);
                        txtOfficerRole.Text = "Officer";
                        lblOfficerMessage.Text = string.Empty;
                    }
                    else
                    {
                        lblOfficerMessage.Text = "Officer details not found.";
                    }
                }
                else
                {
                    lblOfficerMessage.Text = "Unable to load Officer details.";
                }
            }
            catch
            {
                lblOfficerMessage.Text = "Officer API connection failed.";
            }
        }

        // Load All Farmers
        private void LoadFarmers()
        {
            if (!UseApi)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("FarmerID");
                dt.Columns.Add("FarmerNIC");
                dt.Columns.Add("Farmername");
                dt.Columns.Add("FarmerPhoneNo");

                dt.Rows.Add("101", "981234567V", "Nethmini Senarathna", "0766737857");
                dt.Rows.Add("102", "200012345678", "Kamal Perera", "0712345678");

                gvFarmers.DataSource = dt;
                gvFarmers.DataBind();
                lblFarmerMessage.Text = string.Empty;
                return;
            }

            try
            {
                string url = FARMER_API + "GetFarmerDetails";
                HttpResponseMessage response = client.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    List<FarmerData> farmers = serializer.Deserialize<List<FarmerData>>(json);

                    gvFarmers.DataSource = farmers;
                    gvFarmers.DataBind();
                }
                else
                {
                    lblFarmerMessage.Text = "Unable to load Farmer details.";
                }
            }
            catch
            {
                lblFarmerMessage.Text = "Farmer API connection failed.";
            }
        }

        // Edit Farmer
        protected void gvFarmers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvFarmers.EditIndex = e.NewEditIndex;
            LoadFarmers();
        }

        // Cancel Edit
        protected void gvFarmers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvFarmers.EditIndex = -1;
            LoadFarmers();
        }

        // Update Farmer
        protected void gvFarmers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvFarmers.Rows[e.RowIndex];
            string farmerName = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            string phone = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            if (!UseApi)
            {
                gvFarmers.EditIndex = -1;
                lblFarmerMessage.ForeColor = System.Drawing.Color.Green;
                lblFarmerMessage.Text = "UI Preview: Updated farmer (" + farmerName + ", " + phone + ").";
                LoadFarmers();
                return;
            }

            try
            {
                int farmerID = Convert.ToInt32(gvFarmers.DataKeys[e.RowIndex].Value);
                string nic = HttpUtility.HtmlDecode(row.Cells[1].Text);

                FarmerUpdateData farmer = new FarmerUpdateData
                {
                    FarmerID = farmerID,
                    FarmerNIC = nic,
                    Farmername = farmerName,
                    FarmerPhoneNo = phone,
                    FarmerPassword = null
                };

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(farmer);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = client.PutAsync(FARMER_API + "UpdateFarmer", content).Result;

                if (response.IsSuccessStatusCode)
                {
                    gvFarmers.EditIndex = -1;
                    lblFarmerMessage.ForeColor = System.Drawing.Color.Green;
                    lblFarmerMessage.Text = "Farmer details updated successfully!";
                    LoadFarmers();
                }
                else
                {
                    lblFarmerMessage.ForeColor = System.Drawing.Color.Red;
                    lblFarmerMessage.Text = "Farmer update failed.";
                }
            }
            catch
            {
                lblFarmerMessage.ForeColor = System.Drawing.Color.Red;
                lblFarmerMessage.Text = "Please check Farmer details and API connection.";
            }
        }

        // Logout
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        public class OfficerData
        {
            public int OfficerID { get; set; }
            public string OfficerNIC { get; set; }
            public string OfficerName { get; set; }
            public string OfficerPhoneNo { get; set; }
        }

        public class FarmerData
        {
            public int FarmerID { get; set; }
            public string FarmerNIC { get; set; }
            public string Farmername { get; set; }
            public string FarmerPhoneNo { get; set; }
        }

        public class FarmerUpdateData
        {
            public int FarmerID { get; set; }
            public string FarmerNIC { get; set; }
            public string Farmername { get; set; }
            public string FarmerPhoneNo { get; set; }
            public string FarmerPassword { get; set; }
        }

        protected void gvFarmers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}