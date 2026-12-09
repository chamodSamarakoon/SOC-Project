<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SuplierDashboard.aspx.cs" Inherits="AgriConnect.WebForms.SuplierDashboard" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect SuplierDashbord</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
            color: #263b2e;
        }

        .register-container {
            width: 100%;
            max-width: 860px;
            margin: 30px auto;
            padding: 30px;
            background-color: white;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
            overflow: hidden;
        }

        .topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
        }

        .nav-group {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
        }

        h1 {
            color: #174d32;
            text-align: left;
            font-size: 30px;
            font-weight: bold;
            margin: 0 0 8px 0;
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
        }

        .form-control:focus {
            border-color: #174d32;
            outline: none;
            box-shadow: 0 0 5px rgba(23,77,50,0.3);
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

        .profile-btn {
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            padding: 8px 18px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
        }

        .profile-btn:hover {
            background-color: #66856d;
        }

        .status-msg {
            display: block;
            margin: 10px 0;
            font-weight: bold;
        }

        .table-responsive {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e0e0d5;
            border-radius: 6px;
        }

        .grid-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
            background-color: #ffffff;
        }

        .grid-table th {
            background-color: #174d32;
            color: #ffffff;
            text-align: left;
            padding: 10px 12px;
            white-space: nowrap;
        }

        .grid-table td {
            padding: 9px 12px;
            border-bottom: 1px solid #e6e6de;
            color: #222222;
            overflow-wrap: anywhere;
        }

        .grid-table tr:nth-child(even) td {
            background-color: #f9f8f4;
        }

        .grid-table tr:last-child td {
            border-bottom: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <div class="topbar">
                <div>
                    <h1>AgriConnect - Supplier Dashboard</h1>
                    <p style="margin: 0;">Welcome, <strong><asp:Label ID="lblSupplierEmail" runat="server"></asp:Label></strong></p>
                </div>
                <div class="nav-group">
                    <asp:Button ID="btnProfile" runat="server" Text="Profile" CssClass="profile-btn"
                        CausesValidation="false" OnClick="btnProfile_Click" />

                    <asp:Button ID="btnOrder" runat="server" Text="Orders" CssClass="profile-btn"
                        CausesValidation="false" OnClick="SupplierOrder_Click" />

                    <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="profile-btn"
                        style="background-color: #c0392b;"
                        CausesValidation="false" OnClick="btnLogout_Click" />
                </div>
            </div>

            <hr style="margin: 18px 0;" />

            <h3>Available Farmer Supply Requests</h3>
            <div class="table-responsive">
                <asp:GridView ID="gvAllRequests" runat="server" AutoGenerateColumns="true"
                    CssClass="grid-table" EmptyDataText="No approved farmer supply requests available yet.">
                </asp:GridView>
            </div>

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

            <asp:Label ID="lblQuoteStatus" runat="server" CssClass="status-msg" ForeColor="Green"></asp:Label>

            <asp:Button ID="btnSubmitQuote" runat="server" Text="Submit Quotation"
                CssClass="register-btn" OnClick="btnSubmitQuote_Click" />

            <hr style="margin: 25px 0;" />

            <h3>My Submitted Quotations</h3>
            <div class="table-responsive">
                <asp:GridView ID="gvQuotations" runat="server" AutoGenerateColumns="true"
                    CssClass="grid-table" EmptyDataText="No quotations submitted yet.">
                </asp:GridView>
            </div>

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