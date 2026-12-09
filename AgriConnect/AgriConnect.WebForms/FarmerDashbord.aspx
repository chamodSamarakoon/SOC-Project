<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FarmerDashbord.aspx.cs" Inherits="AgriConnect.WebForms.FarmerDashbord" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect FarmerDashboard</title>
    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
        }

        .register-container {
            width: 100%;
            max-width: 860px;
            margin: 30px auto;
            padding: 30px;
            background-color: white;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.12);
            box-sizing: border-box;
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

        .form-control:focus {
            border-color: #174d32;
            outline: none;
            box-shadow: 0 0 5px rgba(23, 77, 50, 0.3);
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
            margin-top: 8px;
        }

        .register-btn:hover {
            background-color: #286443;
        }

        .profile-btn {
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            padding: 8px 14px;
            font-size: 13px;
            font-weight: bold;
            cursor: pointer;
            margin-right: 8px;
        }

        .profile-btn:hover {
            background-color: #66856d;
        }

        .profile-btn:disabled {
            background-color: #8fa398;
            cursor: not-allowed;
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
            box-sizing: border-box;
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
            word-break: break-word;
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
            <div style="display: flex; justify-content: space-between; align-items: center;">
                <div>
                    <h1>AgriConnect - Farmer Dashboard</h1>
                    <p>Welcome, <strong><asp:Label ID="lblFarmerEmail" runat="server"></asp:Label></strong></p>
                </div>
            </div>

            <div>
                <asp:Button ID="btnProfile" runat="server" Text="Profile" CssClass="profile-btn"
                    CausesValidation="false" OnClick="btnProfile_Click" />

                <asp:Button ID="btnOrder" runat="server" Text="My Orders" CssClass="profile-btn"
                    CausesValidation="false" OnClick="btnOrder_Click" />

                <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="profile-btn"
                    style="background-color: #c0392b;"
                    CausesValidation="false" OnClick="btnLogout_Click" />

            </div>

            <hr />

            <h3>Create New Supply Request</h3>

            <div class="form-group">
                <label>Item / Crop Supply Needed</label>
                <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control"
                    placeholder="e.g., Organic Fertilizer, Paddy Seeds"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Quantity (grams)</label>
                <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control"
                    placeholder="please enter in grams (e.g., 5000)"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Location</label>
                <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control"
                    placeholder="e.g., Kurunegala, Galigamuwa"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Preferred Date</label>
                <asp:TextBox ID="txtPreferredDate" runat="server" CssClass="form-control"
                    TextMode="Date"></asp:TextBox>
            </div>

            <asp:Label ID="lblRequestStatus" runat="server" CssClass="status-msg" ForeColor="Green"></asp:Label>

            <asp:Button ID="btnSubmitRequest" runat="server" Text="Submit Supply Request"
                CssClass="register-btn" OnClick="btnSubmitRequest_Click" />

            <hr style="margin: 25px 0;" />

            <h3>My Supply Requests</h3>
            <div class="table-responsive">
                <asp:GridView ID="gvSupplyRequests" runat="server" AutoGenerateColumns="true"
                    CssClass="grid-table" EmptyDataText="No supply requests submitted yet."
                    OnSelectedIndexChanged="gvSupplyRequests_SelectedIndexChanged">
                </asp:GridView>
            </div>

            <hr style="margin: 25px 0;" />

            <h3>Quotations for My Supply Requests</h3>
            <div class="table-responsive">
                <asp:GridView ID="gvFarmerQuotations" runat="server" AutoGenerateColumns="false"
                    CssClass="grid-table"
                    DataKeyNames="QuotationID,RequestID,SupplierNIC,Item,Quantity,Price,Location,Delivery Date,Status"
                    OnRowDataBound="gvFarmerQuotations_RowDataBound"
                    OnRowCommand="gvFarmerQuotations_RowCommand"
                    EmptyDataText="No quotations received for your supply requests yet.">
                    <Columns>
                        <asp:BoundField DataField="QuotationID" HeaderText="Quotation ID" />
                        <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                        <asp:BoundField DataField="SupplierNIC" HeaderText="Supplier NIC" />
                        <asp:BoundField DataField="Item" HeaderText="Item" />
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                        <asp:BoundField DataField="Price" HeaderText="Price" />
                        <asp:BoundField DataField="Location" HeaderText="Location" />
                        <asp:BoundField DataField="Delivery Date" HeaderText="Delivery Date" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnConfirmOrder" runat="server"
                                    Text="Confirm Order"
                                    CommandName="ConfirmOrder"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    OnClientClick="this.disabled = true; this.value = 'Confirming...';"
                                    UseSubmitBehavior="false"
                                    CssClass="profile-btn" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>