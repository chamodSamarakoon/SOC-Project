<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CropListing.aspx.cs" Inherits="AgriConnect.WebForms.CropListing" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect - Crop Listing</title>
    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 25px;
        }

        .page-container {
            max-width: 1050px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 30px;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.1);
        }

        .header {
            text-align: center;
            margin-bottom: 25px;
        }

        .header h1 {
            color: #174d32;
            font-size: 32px;
            margin: 0 0 6px 0;
        }

        .header p {
            color: #66856d;
            font-size: 16px;
            margin: 0;
        }

        .contact-banner {
            background-color: #eaf5ee;
            border: 2px solid #174d32;
            color: #174d32;
            padding: 16px 20px;
            border-radius: 8px;
            margin-bottom: 25px;
            font-size: 16px;
            font-weight: bold;
            text-align: center;
        }

        .crop-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(290px, 1fr));
            gap: 22px;
        }

        .crop-card {
            background-color: #faf9f5;
            border: 1px solid #dcdcd0;
            border-radius: 10px;
            overflow: hidden;
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        .crop-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 8px 18px rgba(23, 77, 50, 0.16);
            border-color: #174d32;
        }

        .crop-img {
            width: 100%;
            height: 175px;
            object-fit: cover;
            background-color: #e4ece6;
            border-bottom: 1px solid #dcdcd0;
        }

        .card-body {
            padding: 16px 18px 18px 18px;
            display: flex;
            flex-direction: column;
            flex-grow: 1;
            justify-content: space-between;
        }

        .crop-name {
            color: #174d32;
            font-size: 20px;
            font-weight: bold;
            margin: 0 0 6px 0;
        }

        .crop-desc {
            color: #555555;
            font-size: 13px;
            line-height: 1.4;
            margin-bottom: 10px;
        }

        .crop-detail {
            color: #333333;
            font-size: 13.5px;
            margin: 3px 0;
        }

        .farmer-label {
            color: #66856d;
            font-size: 13px;
            font-weight: bold;
            margin-top: 8px;
            margin-bottom: 14px;
        }

        .contact-btn {
            width: 100%;
            padding: 11px;
            background-color: #174d32;
            color: #ffffff;
            border: none;
            border-radius: 6px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
        }

        .contact-btn:hover {
            background-color: #66856d;
        }

        .nav-links {
            margin-top: 25px;
            text-align: center;
        }

        .nav-links a {
            color: #174d32;
            font-weight: bold;
            text-decoration: none;
            margin: 0 12px;
        }

        .nav-links a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-container">
            <div class="header">
                <h1>AgriConnect</h1>
                <p>Fresh Crop Listings — Click "Contact" below any crop to view the Farmer's phone number</p>
            </div>

            <asp:Panel ID="pnlContactBox" runat="server" Visible="false" CssClass="contact-banner">
                <asp:Label ID="lblContactInfo" runat="server" />
            </asp:Panel>

            <div class="crop-grid">
                <asp:Repeater ID="rptCrops" runat="server" OnItemCommand="rptCrops_ItemCommand">
                    <ItemTemplate>
                        <div class="crop-card">
                            <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("CropName") %>' class="crop-img" />

                            <div class="card-body">
                                <div>
                                    <div class="crop-name"><%# Eval("CropName") %></div>
                                    <div class="crop-desc"><%# Eval("Description") %></div>
                                    <div class="crop-detail"><strong>Quantity:</strong> <%# Eval("Quantity") %></div>
                                    <div class="crop-detail"><strong>Price:</strong> <%# Eval("Price") %></div>
                                    <div class="crop-detail"><strong>Location:</strong> <%# Eval("Location") %></div>
                                    <div class="crop-detail"><strong>Harvest Date:</strong> <%# Eval("HarvestDate") %></div>
                                    <div class="farmer-label">Farmer: <%# Eval("FarmerName") %></div>
                                </div>

                                <asp:Button ID="btnShowContact" runat="server"
                                    Text="Contact"
                                    CssClass="contact-btn"
                                    CommandName="ShowContact"
                                    CommandArgument='<%# Eval("FarmerName") + "|" + Eval("CropName") + "|" + Eval("ContactNumber") + "|" + Eval("Location") %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="nav-links">
                <a href="Login.aspx">Back to Login</a>
                <a href="RegistrationUI.aspx">Register</a>
            </div>
        </div>
    </form>
</body>
</html>