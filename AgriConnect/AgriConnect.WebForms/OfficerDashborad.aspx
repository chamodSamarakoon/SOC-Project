<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="OfficerDashborad.aspx.cs" Inherits="AgriConnect.WebForms.OfficerDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect Officer Dashboard</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 30px 15px;
            color: #263b2e;
        }

        .dashboard-container {
            width: 100%;
            max-width: 1020px;
            margin: 0 auto;
            background-color: #ffffff;
            padding: 30px;
            border-radius: 14px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.08);
            overflow: hidden;
        }

        .topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            border-bottom: 1px solid #e6ebe6;
            padding-bottom: 18px;
            margin-bottom: 24px;
        }

        .topbar h1 {
            color: #174d32;
            font-size: 28px;
            margin: 0 0 6px 0;
        }

        .topbar p {
            color: #66856d;
            font-size: 16px;
            margin: 0;
            font-weight: bold;
        }

        .nav-buttons {
            display: flex;
            gap: 10px;
        }

        .btn-profile {
            background-color: #174d32;
            color: #ffffff;
            border: none;
            border-radius: 6px;
            padding: 9px 18px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-profile:hover {
            background-color: #286443;
        }

        .btn-logout {
            background-color: #c0392b;
            color: #ffffff;
            border: none;
            border-radius: 6px;
            padding: 9px 18px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-logout:hover {
            background-color: #a93226;
        }

        .status-banner {
            display: block;
            margin-bottom: 18px;
            font-weight: bold;
            font-size: 14px;
        }

        .section-box {
            width: 100%;
            margin-bottom: 32px;
            min-width: 0;
        }

        .section-box h2 {
            color: #174d32;
            font-size: 20px;
            margin: 0 0 6px 0;
        }

        .section-desc {
            color: #66856d;
            font-size: 13px;
            margin: 0 0 14px 0;
        }

        .table-responsive {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e4eee7;
            border-radius: 8px;
        }

        .grid-table {
            width: 100%;
            border-collapse: collapse;
            background-color: #ffffff;
        }

        .grid-table th {
            background-color: #174d32;
            color: #ffffff;
            padding: 12px 14px;
            text-align: left;
            font-size: 14px;
            white-space: nowrap;
        }

        .grid-table td {
            padding: 12px 14px;
            border-bottom: 1px solid #e4eee7;
            font-size: 14px;
            overflow-wrap: anywhere;
        }

        .grid-table tr:last-child td {
            border-bottom: none;
        }

        .grid-table tr:hover td {
            background-color: #f7fbf7;
        }

        .btn-approve {
            background-color: #1e8449;
            color: #ffffff;
            border: none;
            border-radius: 5px;
            padding: 6px 12px;
            font-size: 13px;
            font-weight: bold;
            cursor: pointer;
            margin-right: 6px;
        }

        .btn-approve:hover {
            background-color: #196f3d;
        }

        .btn-decline {
            background-color: #c0392b;
            color: #ffffff;
            border: none;
            border-radius: 5px;
            padding: 6px 12px;
            font-size: 13px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-decline:hover {
            background-color: #a93226;
        }

        .grid-table td:last-child,
        .grid-table th:last-child {
            white-space: nowrap;
            overflow-wrap: normal;
        }

        .grid-table td:last-child .btn-approve,
        .grid-table td:last-child .btn-decline {
            display: inline-block;
            margin-bottom: 0;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">

            <!-- HEADER -->
            <div class="topbar">
                <div>
                    <h1>AgriConnect</h1>
                    <p>Officer Dashboard</p>
                </div>

                <div class="nav-buttons">
                    <asp:Button ID="btnProfile" runat="server" Text="Profile"
                        CssClass="btn-profile" CausesValidation="false"
                        OnClick="btnProfile_Click" />
                    <asp:Button ID="btnLogout" runat="server" Text="Logout"
                        CssClass="btn-logout" CausesValidation="false"
                        OnClick="btnLogout_Click" />
                </div>
            </div>

            <asp:Label ID="lblStatusMessage" runat="server" CssClass="status-banner"></asp:Label>

            <!-- 1. SUPPLY REQUESTS MANAGEMENT -->
            <div class="section-box">
                <h2>Supply Requests Management</h2>
                <p class="section-desc">Review submitted farmer supply requests and approve or decline them.</p>

                <div class="table-responsive">
                    <asp:GridView ID="gvSuppliers" runat="server" CssClass="grid-table"
                        AutoGenerateColumns="false" DataKeyNames="RequestID"
                        EmptyDataText="No supply requests found."
                        OnRowCommand="gvSuppliers_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                            <asp:BoundField DataField="NIC" HeaderText="Farmer NIC" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item / Supply" />
                            <asp:BoundField DataField="Quantity" HeaderText="Quantity (g)" />
                            <asp:BoundField DataField="Location" HeaderText="Location" />
                            <asp:BoundField DataField="RequestDate" HeaderText="Request Date" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnApproveSupplier" runat="server" Text="Approve"
                                        CssClass="btn-approve" CommandName="ApproveSupplier"
                                        CommandArgument='<%# Eval("RequestID") %>' CausesValidation="false" />
                                    <asp:Button ID="btnDeclineSupplier" runat="server" Text="Decline"
                                        CssClass="btn-decline" CommandName="DeclineSupplier"
                                        CommandArgument='<%# Eval("RequestID") %>' CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- 2. QUOTATION MANAGEMENT -->
            <div class="section-box">
                <h2>Quotation Management</h2>
                <p class="section-desc">Review submitted supplier quotations and approve or decline them.</p>

                <div class="table-responsive">
                    <asp:GridView ID="gvQuotations" runat="server" CssClass="grid-table"
                        AutoGenerateColumns="false" DataKeyNames="QuotationID"
                        EmptyDataText="No supplier quotations found."
                        OnRowCommand="gvQuotations_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="QuotationID" HeaderText="Quotation ID" />
                            <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                            <asp:BoundField DataField="Item" HeaderText="Item" />
                            <asp:BoundField DataField="QuotedPrice" HeaderText="Quoted Price (LKR)" />
                            <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnApproveQuotation" runat="server" Text="Approve"
                                        CssClass="btn-approve" CommandName="ApproveQuotation"
                                        CommandArgument='<%# Eval("QuotationID") %>' CausesValidation="false" />
                                    <asp:Button ID="btnDeclineQuotation" runat="server" Text="Decline"
                                        CssClass="btn-decline" CommandName="DeclineQuotation"
                                        CommandArgument='<%# Eval("QuotationID") %>' CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

        </div>
    </form>
</body>
</html>