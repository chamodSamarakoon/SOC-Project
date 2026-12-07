<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AgriConnect.WebForms.AdminDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect - Admin Dashboard</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: Arial, sans-serif;
        }

        body {
            background-color: #f0f7f0;
            color: #263b2e;
        }

        /* SIDEBAR */
        .sidebar {
            width: 250px;
            height: 100vh;
            background-color: #123c2c;
            position: fixed;
            top: 0;
            left: 0;
            padding: 25px 18px;
            color: #ffffff;
            overflow-y: auto;
        }

        .logo {
            font-size: 25px;
            font-weight: bold;
            text-align: center;
            margin-bottom: 10px;
            color: #ffffff;
        }

        .admin-label {
            text-align: center;
            color: #c4d8cb;
            font-size: 13px;
            margin-bottom: 35px;
        }

        .menu-title {
            color: #9db9a8;
            font-size: 12px;
            margin: 20px 12px 10px;
            text-transform: uppercase;
        }

        .nav-link {
            display: block;
            width: 100%;
            text-align: left;
            background: transparent;
            border: none;
            cursor: pointer;
            color: #ffffff;
            text-decoration: none;
            padding: 12px 15px;
            border-radius: 7px;
            margin-bottom: 8px;
            font-size: 15px;
            font-weight: 600;
            transition: 0.25s;
        }

        .nav-link:hover,
        .nav-link.active {
            background-color: #398653;
            color: #ffffff;
        }

        /* MAIN CONTENT */
        .main {
            margin-left: 275px;
            padding: 32px 35px 32px 15px;
            background-color: #f0f7f0;
            min-height: 100vh;
        }

        .topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 28px;
        }

        .topbar h1 {
            color: #123c2c;
            font-size: 28px;
            font-weight: bold;
        }

        .welcome {
            color: #718078;
            margin-top: 6px;
            font-size: 14px;
        }

        .admin-profile {
            background-color: #e4f1e5;
            padding: 12px 20px;
            border-radius: 10px;
            color: #123c2c;
            font-weight: bold;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
        }

        .section-title {
            color: #1b5738;
            font-size: 19px;
            font-weight: bold;
            margin-bottom: 18px;
        }

        .cards {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 20px;
            margin-bottom: 30px;
        }

        .card {
            background-color: #ffffff;
            padding: 23px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0, 0, 0, 0.05);
            border-left: 5px solid #398653;
        }

        .card-icon {
            font-size: 27px;
            margin-bottom: 12px;
        }

        .card h3 {
            color: #6b7c70;
            font-size: 14px;
            margin-bottom: 10px;
            font-weight: bold;
        }

        .card p {
            color: #17452f;
            font-size: 28px;
            font-weight: bold;
        }

        .management-section {
            background-color: #ffffff;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0, 0, 0, 0.05);
            margin-bottom: 25px;
        }

        .management-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
        }

        .management-item {
            padding: 20px;
            border: 1px solid #d8e9da;
            background-color: #f9fcf9;
            border-radius: 10px;
            transition: 0.25s;
        }

        .management-item:hover {
            border-color: #398653;
            transform: translateY(-3px);
        }

        .management-item h3 {
            color: #245b3c;
            font-size: 16px;
            margin-bottom: 10px;
            font-weight: bold;
        }

        .management-item p {
            color: #7b8980;
            font-size: 13px;
            line-height: 1.5;
        }

        .detail-link {
            display: inline-block;
            margin-top: 15px;
            color: #267344;
            background: transparent;
            border: none;
            padding: 0;
            cursor: pointer;
            text-decoration: none;
            font-size: 14px;
            font-weight: bold;
        }

        .detail-link:hover {
            text-decoration: underline;
        }

        /* DETAIL VIEW PANEL */
        .detail-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }

        .back-btn {
            background-color: #123c2c;
            color: #ffffff;
            border: none;
            padding: 10px 16px;
            border-radius: 7px;
            cursor: pointer;
            font-weight: bold;
            font-size: 13px;
        }

        .back-btn:hover {
            background-color: #398653;
        }

        /* AUDIT LOG FORM */
        .audit-form-box {
            background-color: #f9fcf9;
            border: 1px solid #d8e9da;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 22px;
        }

        .audit-field {
            margin-bottom: 15px;
        }

        .audit-field label {
            display: block;
            font-weight: bold;
            color: #123c2c;
            margin-bottom: 6px;
            font-size: 14px;
        }

        .audit-input {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid #c4d8cb;
            border-radius: 6px;
            font-size: 14px;
            color: #263b2e;
            background-color: #ffffff;
        }

        .audit-input[readonly] {
            background-color: #eef5ef;
            color: #4f6357;
            font-weight: bold;
        }

        .save-audit-btn {
            background-color: #174d32;
            color: #ffffff;
            border: none;
            padding: 10px 24px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
        }

        .save-audit-btn:hover {
            background-color: #398653;
        }

        .grid-table {
            width: 100%;
            border-collapse: collapse;
            background-color: #ffffff;
            margin-top: 10px;
        }

        .grid-table th {
            background-color: #123c2c;
            color: #ffffff;
            padding: 12px 14px;
            text-align: left;
            font-size: 14px;
        }

        .grid-table td {
            padding: 12px 14px;
            border-bottom: 1px solid #e4eee7;
            font-size: 14px;
            color: #263b2e;
        }

        .grid-table tr:hover td {
            background-color: #f4f9f4;
        }

        .footer {
            text-align: center;
            color: #87948b;
            font-size: 13px;
            margin-top: 30px;
            padding: 15px;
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

        @media (max-width: 1000px) {
            .cards {
                grid-template-columns: repeat(2, 1fr);
            }

            .management-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 650px) {
            .sidebar {
                width: 190px;
            }

            .main {
                margin-left: 205px;
                padding: 18px 15px 18px 5px;
            }

            .cards,
            .management-grid {
                grid-template-columns: 1fr;
            }

            .topbar {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- SIDEBAR -->
        <div class="sidebar">
            <div class="logo">AgriConnect</div>
            <div class="admin-label">ADMIN PANEL</div>

            <div class="menu-title">Main Menu</div>

            <asp:LinkButton ID="lnkDashboard" runat="server" CssClass="nav-link active" CommandArgument="Dashboard" OnClick="Navigate_Click">
                🏠 Dashboard
            </asp:LinkButton>
            <asp:LinkButton ID="lnkFarmers" runat="server" CssClass="nav-link" CommandArgument="Farmers" OnClick="Navigate_Click">
                👨‍🌾 Farmers
            </asp:LinkButton>
            <asp:LinkButton ID="lnkBuyers" runat="server" CssClass="nav-link" CommandArgument="Buyers" OnClick="Navigate_Click">
                🛒 Buyers
            </asp:LinkButton>
            <asp:LinkButton ID="lnkSuppliers" runat="server" CssClass="nav-link" CommandArgument="Suppliers" OnClick="Navigate_Click">
                🚜 Suppliers
            </asp:LinkButton>
            <asp:LinkButton ID="lnkOfficers" runat="server" CssClass="nav-link" CommandArgument="Officers" OnClick="Navigate_Click">
                👨‍💼 Officers
            </asp:LinkButton>

            <div class="menu-title">Management</div>

            <asp:LinkButton ID="lnkOrders" runat="server" CssClass="nav-link" CommandArgument="Orders" OnClick="Navigate_Click">
                📦 Orders
            </asp:LinkButton>
            <asp:LinkButton ID="lnkQuotations" runat="server" CssClass="nav-link" CommandArgument="Quotations" OnClick="Navigate_Click">
                📋 Quotations
            </asp:LinkButton>
            <asp:LinkButton ID="lnkRequests" runat="server" CssClass="nav-link" CommandArgument="Requests" OnClick="Navigate_Click">
                📨 Supply Requests
            </asp:LinkButton>
            <asp:LinkButton ID="lnkAuditLog" runat="server" CssClass="nav-link" CommandArgument="AuditLog" OnClick="Navigate_Click">
                📝 Audit Log
            </asp:LinkButton>

            <div class="menu-title">Account</div>

            <a href="Login.aspx" class="nav-link">🚪 Logout</a>
        </div>

        <!-- MAIN CONTENT -->
        <div class="main">
            <div class="topbar">
                <div>
                    <h1>Admin Dashboard</h1>
                    <p class="welcome">Welcome to AgriConnect Management System</p>
                </div>

                <div class="admin-profile">
                    👤 Administrator
                </div>
            </div>

            <!-- 1. MAIN DASHBOARD OVERVIEW PANEL -->
            <asp:Panel ID="pnlDashboardHome" runat="server" Visible="true">
                <h2 class="section-title">Dashboard Overview</h2>

                <div class="cards">
                    <div class="card">
                        <div class="card-icon">👨‍🌾</div>
                        <h3>Total Farmers</h3>
                        <p><asp:Label ID="lblTotalFarmers" runat="server" Text="-" /></p>
                        <asp:LinkButton ID="lnkCardFarmers" runat="server" CssClass="detail-link" CommandArgument="Farmers" OnClick="Navigate_Click">
                            View Details →
                        </asp:LinkButton>
                    </div>

                    <div class="card">
                        <div class="card-icon">🛒</div>
                        <h3>Total Order</h3>
                        <p><asp:Label ID="lblTotalBuyers" runat="server" Text="-" /></p>
                        <asp:LinkButton ID="lnkCardOrders" runat="server" CssClass="detail-link" CommandArgument="Orders" OnClick="Navigate_Click">
                            View Details →
                        </asp:LinkButton>
                    </div>

                    <div class="card">
                        <div class="card-icon">🚜</div>
                        <h3>Total Suppliers</h3>
                        <p><asp:Label ID="lblTotalSuppliers" runat="server" Text="-" /></p>
                        <asp:LinkButton ID="lnkCardSuppliers" runat="server" CssClass="detail-link" CommandArgument="Suppliers" OnClick="Navigate_Click">
                            View Details →
                        </asp:LinkButton>
                    </div>

                    <div class="card">
                        <div class="card-icon">👨‍💼</div>
                        <h3>Total Officers</h3>
                        <p><asp:Label ID="lblTotalOfficers" runat="server" Text="-" /></p>
                        <asp:LinkButton ID="lnkCardOfficers" runat="server" CssClass="detail-link" CommandArgument="Officers" OnClick="Navigate_Click">
                            View Details →
                        </asp:LinkButton>
                    </div>
                </div>

                <!-- USER MANAGEMENT -->
                <div class="management-section">
                    <h2 class="section-title">User Management</h2>

                    <div class="management-grid">
                        <div class="management-item">
                            <h3>👨‍🌾 Manage Farmers</h3>
                            <p>View and manage registered farmers.</p>
                            <asp:LinkButton ID="btnViewFarmers" runat="server" CssClass="detail-link" CommandArgument="Farmers" OnClick="Navigate_Click">
                                View Details →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>🛒 Manage Buyers</h3>
                            <p>View and manage registered buyers.</p>
                            <asp:LinkButton ID="btnViewBuyers" runat="server" CssClass="detail-link" CommandArgument="Buyers" OnClick="Navigate_Click">
                                View Details →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>🚜 Manage Suppliers</h3>
                            <p>View and manage registered suppliers.</p>
                            <asp:LinkButton ID="btnViewSuppliers" runat="server" CssClass="detail-link" CommandArgument="Suppliers" OnClick="Navigate_Click">
                                View Details →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>👨‍💼 Manage Officers</h3>
                            <p>View and manage registered officers.</p>
                            <asp:LinkButton ID="btnViewOfficers" runat="server" CssClass="detail-link" CommandArgument="Officers" OnClick="Navigate_Click">
                                View Details →
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <!-- SYSTEM MANAGEMENT -->
                <div class="management-section">
                    <h2 class="section-title">System Management</h2>

                    <div class="management-grid">
                        <div class="management-item">
                            <h3>📦 Orders</h3>
                            <p>Monitor and view orders placed in the system.</p>
                            <asp:LinkButton ID="btnViewOrders" runat="server" CssClass="detail-link" CommandArgument="Orders" OnClick="Navigate_Click">
                                View Orders →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>📋 Quotations</h3>
                            <p>Monitor quotations created by suppliers.</p>
                            <asp:LinkButton ID="btnViewQuotations" runat="server" CssClass="detail-link" CommandArgument="Quotations" OnClick="Navigate_Click">
                                View Quotations →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>📨 Supply Requests</h3>
                            <p>Monitor supply requests submitted by users.</p>
                            <asp:LinkButton ID="btnViewRequests" runat="server" CssClass="detail-link" CommandArgument="Requests" OnClick="Navigate_Click">
                                View Requests →
                            </asp:LinkButton>
                        </div>

                        <div class="management-item">
                            <h3>📝 Audit Log</h3>
                            <p>Record and view system activity logs in the database.</p>
                            <asp:LinkButton ID="btnViewAuditLog" runat="server" CssClass="detail-link" CommandArgument="AuditLog" OnClick="Navigate_Click">
                                Open Audit Log →
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- 2. DETAIL VIEW PANEL -->
            <asp:Panel ID="pnlSectionDetail" runat="server" Visible="false">
                <div class="management-section">
                    <div class="detail-header">
                        <h2 class="section-title" style="margin-bottom: 0;">
                            <asp:Label ID="lblSectionTitle" runat="server" Text="Section Details" />
                        </h2>
                        <asp:Button ID="btnBackToDashboard" runat="server" Text="← Back to Dashboard" CssClass="back-btn" CommandArgument="Dashboard" OnClick="Navigate_Click" />
                    </div>

                    <!-- AUDIT LOG ENTRY FORM -->
                    <asp:Panel ID="pnlAuditLogForm" runat="server" Visible="false" CssClass="audit-form-box">
                        <div class="audit-field">
                            <label>Timestamp</label>
                            <asp:TextBox ID="txtAuditTimestamp" runat="server" ReadOnly="true" CssClass="audit-input"></asp:TextBox>
                        </div>

                        <div class="audit-field">
                            <label>Target Service</label>
                            <asp:DropDownList ID="ddlTargetService" runat="server" CssClass="audit-input">
                                <asp:ListItem Text="-- Select Target Service --" Value="" />
                                <asp:ListItem Text="Farmer" Value="Farmer" />
                                <asp:ListItem Text="Officer" Value="Officer" />
                                <asp:ListItem Text="Order" Value="Order" />
                                <asp:ListItem Text="Supplier" Value="Supplier" />
                                <asp:ListItem Text="Supplier Request" Value="Supplier Request" />
                                <asp:ListItem Text="Quotation" Value="Quotation" />
                            </asp:DropDownList>
                        </div>

                        <div class="audit-field">
                            <label>Remarks</label>
                            <asp:TextBox ID="txtAuditRemarks" runat="server" TextMode="MultiLine" Rows="3" placeholder="Type remarks here..." CssClass="audit-input"></asp:TextBox>
                        </div>

                        <asp:Button ID="btnSaveAuditLog" runat="server" Text="Save" CssClass="save-audit-btn" CausesValidation="false" OnClick="btnSaveAuditLog_Click" />
                        <asp:Label ID="lblAuditStatus" runat="server" style="margin-left: 14px; font-weight: bold; font-size: 14px;"></asp:Label>
                    </asp:Panel>

                    <asp:GridView ID="gvSectionData" runat="server" CssClass="grid-table" AutoGenerateColumns="true" EmptyDataText="No records found.">
                    </asp:GridView>
                </div>
            </asp:Panel>

            <div class="footer">
                © 2026 AgriConnect. All Rights Reserved.
            </div>

            <div>
                <asp:Button ID="btnProfile" runat="server" Text="Profile" CssClass="register-btn"
                    style="width: auto; padding: 8px 18px; background-color: #174d32; margin-right: 8px;"
                    CausesValidation="false" OnClick="btnProfile_Click" />

                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="register-btn"
                    style="width: auto; padding: 8px 18px; background-color: #c0392b;"
                    CausesValidation="false" OnClick="btnLogout_Click" />
            </div>
        </div>
    </form>
</body>
</html>