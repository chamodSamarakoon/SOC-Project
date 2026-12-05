using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class SuplierDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SavedNIC"] != null)
                {
                    lblSupplierEmail.Text = Session["SavedNIC"].ToString();
                }
                BindGrids();
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Session["SavedRole"] = "Supplier";
            Response.Redirect("Profile.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSubmitQuote_Click(object sender, EventArgs e)
        {
            string item = txtQuoteItem.Text.Trim();
            string price = txtQuotePrice.Text.Trim();
            string deliveryDate = txtDeliveryDate.Text;

            if (string.IsNullOrEmpty(item) || string.IsNullOrEmpty(price))
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Please enter item name and price.";
                return;
            }

            string supplierId = Session["SavedEmail"]?.ToString()
                ?? Session["SavedNIC"]?.ToString()
                ?? "Supplier";

            DataTable dt = GetQuotationsTable();
            dt.Rows.Add(supplierId, item, "LKR " + price, deliveryDate, "Submitted");
            Session["SupplierQuotations"] = dt;

            lblQuoteStatus.ForeColor = System.Drawing.Color.Green;
            lblQuoteStatus.Text = "Quotation submitted successfully!";

            txtQuoteItem.Text = "";
            txtQuotePrice.Text = "";
            txtDeliveryDate.Text = "";

            BindGrids();
        }

        private DataTable GetQuotationsTable()
        {
            if (Session["SupplierQuotations"] != null)
                return (DataTable)Session["SupplierQuotations"];

            DataTable dt = new DataTable();
            dt.Columns.Add("Supplier");
            dt.Columns.Add("Item");
            dt.Columns.Add("Price");
            dt.Columns.Add("DeliveryDate");
            dt.Columns.Add("Status");
            return dt;
        }

        private void BindGrids()
        {
            if (Session["FarmerRequests"] != null)
            {
                gvAllRequests.DataSource = (DataTable)Session["FarmerRequests"];
                gvAllRequests.DataBind();
            }

            gvQuotations.DataSource = GetQuotationsTable();
            gvQuotations.DataBind();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnViewCropListing_Click(object sender, EventArgs e)
        {
            OpenDesktopApp("croplisting");
        }

        protected void btnManageInventory_Click(object sender, EventArgs e)
        {
            OpenDesktopApp("inventory");
        }

        private void OpenDesktopApp(string formName)
        {
            try
            {
                string targetFile = ResolveDesktopTargetPath();

                if (string.IsNullOrEmpty(targetFile))
                {
                    lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                    lblQuoteStatus.Text = "AgriConnect.Desktop build output was not found. Please rebuild AgriConnect.Desktop.";
                    return;
                }

                ProcessStartInfo startInfo;

                if (targetFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = targetFile,
                        Arguments = formName,
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = true
                    };
                }
                else
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = "dotnet",
                        Arguments = $"\"{targetFile}\" {formName}",
                        WorkingDirectory = Path.GetDirectoryName(targetFile),
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                }

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                lblQuoteStatus.ForeColor = System.Drawing.Color.Red;
                lblQuoteStatus.Text = "Error: " + ex.Message;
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
    }
}