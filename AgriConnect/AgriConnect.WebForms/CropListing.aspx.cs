using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriConnect.WebForms
{
    public partial class CropListing : Page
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCropItems();
            }
        }

        private void BindCropItems()
        {
            List<CropItem> crops = new List<CropItem>
            {
                new CropItem
                {
                    CropName = "Organic Nadu Rice",
                    ImageUrl = "https://images.unsplash.com/photo-1586201375761-83865001e31c?auto=format&fit=crop&w=600&q=80",
                    Description = "Freshly milled white Nadu rice grown without chemical fertilizers. Packed in 50kg bags.",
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
                    ImageUrl = "https://images.unsplash.com/photo-1592924357228-91a4daadcfea?auto=format&fit=crop&w=600&q=80",
                    Description = "Grade-A ripe tomatoes harvested this morning, ideal for wholesale and retail markets.",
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
                    ImageUrl = "https://images.unsplash.com/photo-1598170845058-32b9d6a5da37?auto=format&fit=crop&w=600&q=80",
                    Description = "Cleaned, sweet, and crunchy hill-country carrots ready for immediate transport.",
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
                    ImageUrl = "https://images.unsplash.com/photo-1588252303782-cb80119abd6d?auto=format&fit=crop&w=600&q=80",
                    Description = "High-pungency fresh green chillies sorted and packed in ventilated crates.",
                    Quantity = "85 kg",
                    Price = "Rs. 350 / kg",
                    Location = "Anuradhapura",
                    HarvestDate = "2026-12-04",
                    FarmerName = "Ruwan Bandara",
                    ContactNumber = "0705678901"
                },
                new CropItem
                {
                    CropName = "King & Mature Coconuts",
                    ImageUrl = "https://images.unsplash.com/photo-1580984969071-a8da5656c2fb?auto=format&fit=crop&w=600&q=80",
                    Description = "Large-sized mature coconuts from Kurunegala estate, suitable for oil and retail.",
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
                    ImageUrl = "https://images.unsplash.com/photo-1571771894821-ce9b6c11b08e?auto=format&fit=crop&w=600&q=80",
                    Description = "Naturally ripened sweet Ambul banana bunches available for bulk buyers.",
                    Quantity = "150 kg",
                    Price = "Rs. 160 / kg",
                    Location = "Embilipitiya",
                    HarvestDate = "2026-12-04",
                    FarmerName = "Kasun Rathnayake",
                    ContactNumber = "0787890123"
                }
            };

            rptCrops.DataSource = crops;
            rptCrops.DataBind();
        }

        protected void rptCrops_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ShowContact")
            {
                string[] parts = e.CommandArgument.ToString().Split('|');
                if (parts.Length == 4)
                {
                    string farmerName = parts[0];
                    string cropName = parts[1];
                    string contactNumber = parts[2];
                    string location = parts[3];

                    pnlContactBox.Visible = true;
                    lblContactInfo.Text = $"Farmer Contact — {farmerName} ({cropName}, {location}):  {contactNumber}";
                }
            }
        }
    }
}