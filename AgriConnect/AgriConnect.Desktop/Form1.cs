using System;
using System.Drawing;
using System.Windows.Forms;

namespace AgriConnect.Desktop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeLauncherUI();
        }

        private void InitializeLauncherUI()
        {
            this.Text = "AgriConnect Desktop";
            this.Size = new Size(520, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 241, 232); // #f4f1e8

            Label lblHeader = new Label
            {
                Text = "AgriConnect Desktop",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 77, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label lblSub = new Label
            {
                Text = "Select a module below to continue",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(102, 133, 109),
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Top,
                Height = 35
            };

            Button btnCropListing = new Button
            {
                Text = "Crop Listing",
                BackColor = Color.FromArgb(23, 77, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(320, 50),
                Location = new Point(92, 130),
                Cursor = Cursors.Hand
            };
            btnCropListing.FlatAppearance.BorderSize = 0;
            btnCropListing.Click += (s, e) => new CropListingForm().Show();

            Button btnManageInventory = new Button
            {
                Text = "Manage Inventory (Supplier)",
                BackColor = Color.FromArgb(102, 133, 109),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(320, 50),
                Location = new Point(92, 198),
                Cursor = Cursors.Hand
            };
            btnManageInventory.FlatAppearance.BorderSize = 0;
            btnManageInventory.Click += (s, e) => new ManageInventoryForm("Supplier").Show();

            this.Controls.Add(btnManageInventory);
            this.Controls.Add(btnCropListing);
            this.Controls.Add(lblSub);
            this.Controls.Add(lblHeader);
        }
    }
}