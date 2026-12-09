<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FarmerOrders.aspx.cs" Inherits="AgriConnect.WebForms.FarmerOrders" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect - My Orders</title>
    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
        }

        .page-container {
            width: 100%;
            max-width: 920px;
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
            font-size: 28px;
            margin: 0 0 6px 0;
        }

        h3 {
            color: #174d32;
            margin-bottom: 12px;
        }

        .nav-btn {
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

        .nav-btn:hover {
            background-color: #286443;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-container">
            <h1>AgriConnect - Farmer Orders</h1>
            <p>Farmer NIC: <strong><asp:Label ID="lblFarmerNic" runat="server"></asp:Label></strong></p>

            <div>
                <asp:Button ID="btnBackDashboard" runat="server" Text="Back to Dashboard" CssClass="nav-btn"
                    CausesValidation="false" OnClick="btnBackDashboard_Click" />
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="nav-btn"
                    style="background-color: #c0392b;" CausesValidation="false" OnClick="btnLogout_Click" />
            </div>

            <hr style="margin: 20px 0;" />

            <h3>Confirmed Orders (View Only)</h3>
            <asp:Label ID="lblStatus" runat="server" CssClass="status-msg" ForeColor="Red"></asp:Label>

            <div class="table-responsive">
                <asp:GridView ID="gvFarmerOrders" runat="server" AutoGenerateColumns="false"
                    CssClass="grid-table" EmptyDataText="No confirmed orders found for your account.">
                    <Columns>
                        <asp:BoundField DataField="OrderID" HeaderText="Order ID" />
                        <asp:BoundField DataField="QuotationID" HeaderText="Quotation ID" />
                        <asp:BoundField DataField="SupplierNIC" HeaderText="Supplier NIC" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                        <asp:BoundField DataField="Price" HeaderText="Price" />
                        <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date" />
                        <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>