<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SuplierDashboard.aspx.cs" Inherits="AgriConnect.WebForms.SuplierDashboard" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect SuplierDashbord</title>
    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }
        .register-container {
            width: 450px;
            margin: 50px auto;
            padding: 30px;
            background-color: white;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
        }
        h1 {
            color: #174d32;
            text-align: center;
            font-size: 32px;
            font-weight: bold;
            margin-bottom: 10px;
        }
        h2 {
            color: #66856d;
            text-align: center;
            font-size: 20px;
            margin-top: 5px;
        }
        h3 {
            color: #174d32;
            margin-bottom: 12px;
        }
        .form-group {
            margin-bottom: 18px;
        }
        .form-group label {
            display: block;
            color: #174d32;
            font-weight: bold;
            margin-bottom: 7px;
        }
        .form-control {
            width: 100%;
            padding: 11px;
            border: 1px solid #cccccc;
            border-radius: 6px;
            font-size: 14px;
            box-sizing: border-box;
        }
        .register-btn {
            width: 100%;
            padding: 13px;
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
        }
        .register-btn:hover {
            background-color: #66856d;
        }
        .inventory-btn {
            width: 100%;
            padding: 13px;
            background-color: #66856d;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            margin-top: 12px;
        }
        .inventory-btn:hover {
            background-color: #174d32;
        }
        .supplier-actions {
            margin-top: 22px;
            padding-top: 18px;
            border-top: 1px solid #e0e0d5;
        }
        .form-control:focus {
            border-color: #174d32;
            outline: none;
            box-shadow: 0 0 5px rgba(23,77,50,0.3);
        }
        .profile-btn {
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            padding: 8px 18px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
            margin-right: 8px;
        }
        .profile-btn:hover {
            background-color: #66856d;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container" style="max-width: 800px; margin: 30px auto; height: auto;">
            <div style="display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <h1>AgriConnect - Supplier Dashboard</h1>
                    <p>Welcome, <strong><asp:Label ID="lblSupplierEmail" runat="server"></asp:Label></strong></p>
                </div>
                <div>
                    <asp:Button ID="btnProfile" runat="server" Text="Profile" CssClass="register-btn"
                        style="width: auto; padding: 8px 18px; background-color: #174d32; margin-right: 8px;"
                        CausesValidation="false" OnClick="btnProfile_Click" />

                    <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="register-btn"
                        style="width: auto; padding: 8px 18px; background-color: #c0392b;"
                        CausesValidation="false" OnClick="btnLogout_Click" />
                </div>
            </div>

            <hr />

            <h3>Available Farmer Supply Requests</h3>
            <asp:GridView ID="gvAllRequests" runat="server" AutoGenerateColumns="true"
                CssClass="form-control" EmptyDataText="No approved farmer supply requests available yet.">
            </asp:GridView>

            <hr style="margin: 25px 0;" />

            <h3>Send a Quotation</h3>
            <div class="form-group">
                <label>Request ID</label>
                <asp:TextBox ID="txtQuoteRequestId" runat="server" CssClass="form-control"
                    placeholder="Enter approved Request ID (e.g., 1)"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Item Name</label>
                <asp:TextBox ID="txtQuoteItem" runat="server" CssClass="form-control"
                    placeholder="Enter item name from request"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Quantity</label>
                <asp:TextBox ID="txtQuoteQuantity" runat="server" CssClass="form-control"
                    placeholder="e.g., 5000"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Price (LKR)</label>
                <asp:TextBox ID="txtQuotePrice" runat="server" CssClass="form-control"
                    placeholder="e.g., 15000.00"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Delivery Date</label>
                <asp:TextBox ID="txtDeliveryDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>

            <asp:Label ID="lblQuoteStatus" runat="server" ForeColor="Green"></asp:Label>

            <asp:Button ID="btnSubmitQuote" runat="server" Text="Submit Quotation"
                CssClass="register-btn" OnClick="btnSubmitQuote_Click" />

            <hr style="margin: 25px 0;" />

            <h3>My Submitted Quotations</h3>
            <asp:GridView ID="gvQuotations" runat="server" AutoGenerateColumns="true"
                CssClass="form-control" EmptyDataText="No quotations submitted yet.">
            </asp:GridView>

            <div class="supplier-actions">
                <asp:Button ID="btnViewCropListing" runat="server" Text="View Crop Listing"
                    OnClick="btnViewCropListing_Click"
                    CssClass="register-btn" />

                <asp:Button ID="btnManageInventory" runat="server" Text="Manage Inventory"
                    OnClick="btnManageInventory_Click"
                    CssClass="inventory-btn" />
            </div>
        </div>
    </form>
</body>
</html>