using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AgriConnect.Desktop
{
    public partial class CropListingForm : Form
    {
        public class CropItem
        {
            public string CropName { get; set; }
            public string ImageUrl { get; set; }
            public string Description { get; set; }
            public string Quantity { get; set; }
            public string Price { get; set; }
            public string Location { get; set; }
            public string HarvestDate { get; set; }
            public string FarmerName { get; set; }
            public string ContactNumber { get; set; }
        }

        private Panel pnlHeader;
        private Panel pnlContactBanner;
        private Label lblContactInfo;
        private FlowLayoutPanel flpCrops;

        public CropListingForm()
        {
            InitializeCustomUI();
            LoadCropCards();
        }

        private void InitializeCustomUI()
        {
            this.Text = "AgriConnect - Crop Listing";
            this.Size = new Size(1020, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 241, 232); // #f4f1e8
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.FromArgb(23, 77, 50) // #174d32
            };

            Label lblTitle = new Label
            {
                Text = "AgriConnect - Fresh Crop Listings",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 46
            };

            Label lblSubtitle = new Label
            {
                Text = "Click 'Contact' below any crop item to view the Farmer's phone number",
                ForeColor = Color.FromArgb(220, 235, 224),
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill
            };

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            pnlContactBanner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(234, 245, 238),
                Padding = new Padding(12),
                Visible = false
            };

            lblContactInfo = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(23, 77, 50),
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlContactBanner.Controls.Add(lblContactInfo);

            flpCrops = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(25, 20, 20, 20),
                BackColor = Color.FromArgb(244, 241, 232)
            };

            this.Controls.Add(flpCrops);
            this.Controls.Add(pnlContactBanner);
            this.Controls.Add(pnlHeader);
        }

        private void LoadCropCards()
        {
            List<CropItem> crops = new List<CropItem>
            {
                new CropItem
                {
                    CropName = "Organic Nadu Rice",
                    ImageUrl = "https://images.unsplash.com/photo-1586201375761-83865001e31c?auto=format&fit=crop&w=500&q=80",
                    Description = "Freshly milled white Nadu rice grown without chemical fertilizers.",
                    Quantity = "500 kg",
                    Price = "Rs. 210 / kg",
                    Location = "Polonnaruwa",
                    HarvestDate = "2026-11-28",
                    FarmerName = "Sunil Perera",
                    ContactNumber = "0712345678"
                },
                new CropItem
                {
                    CropName = "Fresh Red Tomatoes",
                    ImageUrl = "https://images.unsplash.com/photo-1592924357228-91a4daadcfea?auto=format&fit=crop&w=500&q=80",
                    Description = "Grade-A ripe tomatoes harvested this morning for wholesale buyers.",
                    Quantity = "120 kg",
                    Price = "Rs. 180 / kg",
                    Location = "Nuwara Eliya",
                    HarvestDate = "2026-12-03",
                    FarmerName = "Nimal Silva",
                    ContactNumber = "0773456789"
                },
                new CropItem
                {
                    CropName = "Upcountry Carrots",
                    ImageUrl = "https://images.unsplash.com/photo-1598170845058-32b9d6a5da37?auto=format&fit=crop&w=500&q=80",
                    Description = "Cleaned, sweet, and crunchy hill-country carrots ready for delivery.",
                    Quantity = "200 kg",
                    Price = "Rs. 240 / kg",
                    Location = "Welimada",
                    HarvestDate = "2026-12-02",
                    FarmerName = "Kamal Fernando",
                    ContactNumber = "0764567890"
                },
                new CropItem
                {
                    CropName = "Green Chilli (MI-2)",
                    ImageUrl = "https://images.unsplash.com/photo-1588252303782-cb80119abd6d?auto=format&fit=crop&w=500&q=80",
                    Description = "High-pungency fresh green chillies packed in ventilated crates.",
                    Quantity = "85 kg",
                    Price = "Rs. 350 / kg",
                    Location = "Anuradhapura",
                    HarvestDate = "2026-12-04",
                    FarmerName = "Ruwan Bandara",
                    ContactNumber = "0705678901"
                },
                new CropItem
                {
                    CropName = "Mature Coconuts",
                    ImageUrl = "https://images.unsplash.com/photo-1580984969071-a8da5656c2fb?auto=format&fit=crop&w=500&q=80",
                    Description = "Large-sized mature coconuts from Kurunegala estate.",
                    Quantity = "1,000 nuts",
                    Price = "Rs. 95 / nut",
                    Location = "Kurunegala",
                    HarvestDate = "2026-11-30",
                    FarmerName = "Amila Jayasinghe",
                    ContactNumber = "0756789012"
                },
                new CropItem
                {
                    CropName = "Ambul Bananas",
                    ImageUrl = "https://images.unsplash.com/photo-1571771894821-ce9b6c11b08e?auto=format&fit=crop&w=500&q=80",
                    Description = "Naturally ripened sweet Ambul banana bunches available in bulk.",
                    Quantity = "150 kg",
                    Price = "Rs. 160 / kg",
                    Location = "Embilipitiya",
                    HarvestDate = "2026-12-04",
                    FarmerName = "Kasun Rathnayake",
                    ContactNumber = "0787890123"
                }
            };

            flpCrops.Controls.Clear();
            foreach (var crop in crops)
            {
                flpCrops.Controls.Add(CreateCropCard(crop));
            }
        }

        private Panel CreateCropCard(CropItem crop)
        {
            Panel card = new Panel
            {
                Width = 295,
                Height = 365,
                BackColor = Color.White,
                Margin = new Padding(12),
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox picCrop = new PictureBox
            {
                Width = 293,
                Height = 140,
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(228, 236, 230)
            };

            try
            {
                picCrop.LoadAsync(crop.ImageUrl);
            }
            catch { }

            Label lblCrop = new Label
            {
                Text = crop.CropName,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 77, 50),
                Location = new Point(12, 148),
                AutoSize = true
            };

            Label lblDesc = new Label
            {
                Text = crop.Description,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(85, 85, 85),
                Location = new Point(12, 174),
                Size = new Size(268, 34)
            };

            Label lblDetails = new Label
            {
                Text = $"Quantity: {crop.Quantity}   |   Price: {crop.Price}\nLocation: {crop.Location}   |   Harvest: {crop.HarvestDate}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(12, 212),
                Size = new Size(270, 38)
            };

            Label lblFarmer = new Label
            {
                Text = "Farmer: " + crop.FarmerName,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(102, 133, 109),
                Location = new Point(12, 256),
                AutoSize = true
            };

            Button btnContact = new Button
            {
                Text = "Contact",
                BackColor = Color.FromArgb(23, 77, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(268, 38),
                Location = new Point(12, 298),
                Cursor = Cursors.Hand
            };
            btnContact.FlatAppearance.BorderSize = 0;

            btnContact.Click += (s, e) =>
            {
                pnlContactBanner.Visible = true;
                lblContactInfo.Text = $"Farmer Contact — {crop.FarmerName} ({crop.CropName}, {crop.Location}):   {crop.ContactNumber}";
            };

            card.Controls.AddRange(new Control[] { picCrop, lblCrop, lblDesc, lblDetails, lblFarmer, btnContact });
            return card;
        }
    }
}