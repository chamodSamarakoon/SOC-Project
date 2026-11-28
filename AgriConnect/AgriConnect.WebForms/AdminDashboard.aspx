<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AgriConnect.WebForms.AdminDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect-AdminDashborad</title>
        <style>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: Arial, sans-serif;
        }

        body {
            background: #f4f7f4;
        }

        .sidebar {
            width: 250px;
            height: 100vh;
            background: #123c2c;
            position: fixed;
            top: 0;
            left: 0;
            padding: 25px 18px;
            color: white;
        }

        .logo {
            font-size: 25px;
            font-weight: bold;
            text-align: center;
            margin-bottom: 10px;
        }

        .admin-label {
            text-align: center;
            color: #c4d8cb;
            font-size: 13px;
            margin-bottom: 40px;
        }

        .menu-title {
            color: #9db9a8;
            font-size: 12px;
            margin: 20px 12px 12px;
            text-transform: uppercase;
        }

        .sidebar a {
            display: block;
            color: #e5eee8;
            text-decoration: none;
            padding: 13px 15px;
            border-radius: 7px;
            margin-bottom: 8px;
            font-size: 15px;
            transition: 0.3s;
        }

        .sidebar a:hover,
        .sidebar a.active {
            background: #26734d;
            color: white;
        }

        .main {
            margin-left: 250px;
            padding: 30px;
        }

        .topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 30px;
        }

        .topbar h1 {
            color: #173d2c;
            font-size: 28px;
        }

        .welcome {
            color: #718078;
            margin-top: 7px;
            font-size: 14px;
        }

        .admin-profile {
            background: white;
            padding: 12px 20px;
            border-radius: 10px;
            color: #17452f;
            font-weight: bold;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
        }

        .section-title {
            color: #244b36;
            font-size: 19px;
            margin-bottom: 18px;
        }

        .cards {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 20px;
            margin-bottom: 35px;
        }

        .card {
            background: white;
            padding: 23px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.05);
            border-left: 5px solid #31965c;
        }

        .card-icon {
            font-size: 27px;
            margin-bottom: 15px;
        }

        .card h3 {
            color: #6b7c70;
            font-size: 14px;
            margin-bottom: 12px;
        }

        .card p {
            color: #17452f;
            font-size: 28px;
            font-weight: bold;
        }

        .management-section {
            background: white;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.05);
            margin-bottom: 25px;
        }

        .management-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
        }

        .management-item {
            padding: 20px;
            border: 1px solid #e4eee7;
            border-radius: 10px;
            transition: 0.3s;
        }

        .management-item:hover {
            border-color: #31965c;
            transform: translateY(-3px);
        }

        .management-item h3 {
            color: #1d5538;
            font-size: 16px;
            margin-bottom: 10px;
        }

        .management-item p {
            color: #7b8980;
            font-size: 13px;
            line-height: 1.5;
        }

        .management-item a {
            display: inline-block;
            margin-top: 15px;
            color: #21834b;
            text-decoration: none;
            font-size: 14px;
            font-weight: bold;
        }

        .footer {
            text-align: center;
            color: #87948b;
            font-size: 13px;
            margin-top: 30px;
            padding: 15px;
        }

        @media(max-width: 1000px) {
            .cards {
                grid-template-columns: repeat(2, 1fr);
            }

            .management-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media(max-width: 650px) {
            .sidebar {
                width: 190px;
            }

            .main {
                margin-left: 190px;
                padding: 15px;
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
        /* MAIN THEME */

body {
    font-family: Arial, sans-serif !important;
    background-color: #f0f7f0;
    color: #263b2e;
}

/* ALL TEXT */

h1, h2, h3, p, a, span, div {
    font-family: Arial, sans-serif;
}

h1 {
    color: #123c2c;
    font-weight: bold;
}

h2 {
    color: #1b5738;
    font-weight: bold;
}

h3 {
    color: #245b3c;
    font-weight: bold;
}

/* SIDEBAR */

.sidebar {
    background-color: #123c2c;
}

/* SIDEBAR MENU */

.sidebar a {
    color: #ffffff;
    font-weight: 600;
}

.sidebar a:hover,
.sidebar a.active {
    background-color: #398653;
    color: #ffffff;
}

/* MAIN BACKGROUND */

.main {
    background-color: #f0f7f0;
}

/* DASHBOARD CARDS */

.card {
    background-color: #ffffff;
    border-left: 5px solid #398653;
    border-radius: 12px;
}

/* MANAGEMENT BOXES */

.management-section {
    background-color: #ffffff;
}

.management-item {
    background-color: #f9fcf9;
    border: 1px solid #d8e9da;
}

.management-item:hover {
    border-color: #398653;
}

/* LINKS */

.management-item a {
    color: #267344;
    font-weight: bold;
}

/* ADMIN PROFILE */

.admin-profile {
    color: #123c2c;
    background-color: #e4f1e5;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="sidebar">

        <div class="logo">AgriConnect</div>
        <div class="admin-label">ADMIN PANEL</div>

        <div class="menu-title">Main Menu</div>

        <a href="AdminDashboard.aspx" class="active">
            🏠 Dashboard
        </a>

        <a href="#farmers">👨‍🌾 Farmers</a>
        <a href="#buyers">🛒 Buyers</a>
        <a href="#suppliers">🚜 Suppliers</a>
        <a href="#officers">👨‍💼 Officers</a>

        <div class="menu-title">Management</div>

        <a href="#orders">📦 Orders</a>
        <a href="#quotations">📋 Quotations</a>
        <a href="#requests">📨 Supply Requests</a>

        <div class="menu-title">Account</div>

        <a href="Login.aspx">🚪 Logout</a>

    </div>


    <!-- MAIN CONTENT -->
    <div class="main">

        <div class="topbar">

            <div>
                <h1>Admin Dashboard</h1>
                <p class="welcome">
                    Welcome to AgriConnect Management System
                </p>
            </div>

            <div class="admin-profile">
                👤 Administrator
            </div>

        </div>


        <!-- OVERVIEW -->
        <h2 class="section-title">Dashboard Overview</h2>

        <div class="cards">

            <div class="card">
                <div class="card-icon">👨‍🌾</div>
                <h3>Total Farmers</h3>
                <p>-</p>
            </div>

            <div class="card">
                <div class="card-icon">🛒</div>
                <h3>Total Buyers</h3>
                <p>-</p>
            </div>

            <div class="card">
                <div class="card-icon">🚜</div>
                <h3>Total Suppliers</h3>
                <p>-</p>
            </div>

            <div class="card">
                <div class="card-icon">👨‍💼</div>
                <h3>Total Officers</h3>
                <p>-</p>
            </div>

        </div>


        <!-- USER MANAGEMENT -->
        <div class="management-section">

            <h2 class="section-title">User Management</h2>

            <div class="management-grid">

                <div class="management-item" id="farmers">
                    <h3>👨‍🌾 Manage Farmers</h3>
                    <p>View and manage registered farmers.</p>
                    <a href="#farmers">View Details →</a>
                </div>

                <div class="management-item" id="buyers">
                    <h3>🛒 Manage Buyers</h3>
                    <p>View and manage registered buyers.</p>
                    <a href="#buyers">View Details →</a>
                </div>

                <div class="management-item" id="suppliers">
                    <h3>🚜 Manage Suppliers</h3>
                    <p>View and manage registered suppliers.</p>
                    <a href="#suppliers">View Details →</a>
                </div>

                <div class="management-item" id="officers">
                    <h3>👨‍💼 Manage Officers</h3>
                    <p>View and manage registered officers.</p>
                    <a href="#officers">View Details →</a>
                </div>

            </div>

        </div>


        <!-- SYSTEM MANAGEMENT -->
        <div class="management-section">

            <h2 class="section-title">System Management</h2>

            <div class="management-grid">

                <div class="management-item" id="orders">
                    <h3>📦 Orders</h3>
                    <p>Monitor and view orders placed in the system.</p>
                    <a href="#orders">View Orders →</a>
                </div>

                <div class="management-item" id="quotations">
                    <h3>📋 Quotations</h3>
                    <p>Monitor quotations created by suppliers.</p>
                    <a href="#quotations">View Quotations →</a>
                </div>

                <div class="management-item" id="requests">
                    <h3>📨 Supply Requests</h3>
                    <p>Monitor supply requests submitted by users.</p>
                    <a href="#requests">View Requests →</a>
                </div>

            </div>

        </div>


        <div class="footer">
            © 2026 AgriConnect. All Rights Reserved.
        </div>

    </div>

</form>

</body>
</html>

