<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OfficerDashboard.aspx.cs" Inherits="AgriConnect.WebForms.OfficerDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect OfficerDashboard</title>
       <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }

        .dashboard-container {
            max-width: 850px;
            margin: 40px auto;
            padding: 30px;
            background-color: white;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
        }

        .header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
        }

        h1 {
            color: #174d32;
            text-align: center;
            font-size: 30px;
            margin-bottom: 10px;
        }

        h2 {
            color: #66856d;
            text-align: center;
            font-size: 22px;
        }

        h3 {
            color: #174d32;
            margin-top: 25px;
        }

        .profile-box {
            background-color: #f0f7ef;
            padding: 20px;
            border-radius: 10px;
            border: 1px solid #d6e7d5;
            margin-top: 20px;
        }

        .form-group {
            margin-bottom: 16px;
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
            border-color: #66856d;
            outline: none;
            box-shadow: 0 0 5px rgba(23,77,50,0.2);
        }

        .register-btn {
            padding: 12px 22px;
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
        }

        .register-btn:hover {
            background-color: #286b48;
        }

        .logout-btn {
            background-color: #c0392b;
            padding: 10px 18px;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        .message {
            display: block;
            margin-top: 15px;
            font-weight: bold;
        }

        @media(max-width:600px) {
            .dashboard-container {
                padding: 18px;
            }

            .header {
                flex-direction: column;
            }

            h1 {
                font-size: 24px;
            }
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="dashboard-container">

            <div class="header">
                <div>
                    <h1>AgriConnect</h1>
                    <h2>Officer Dashboard</h2>
                </div>

                <asp:Button ID="btnLogout" runat="server"
                    Text="Logout"
                    CssClass="logout-btn"
                    CausesValidation="false"
                    OnClick="btnLogout_Click" />
            </div>

            <hr />

            <h3>Officer Profile Details</h3>

            <div class="profile-box">

                <div class="form-group">
                    <label>Officer ID</label>
                    <asp:Label ID="lblOfficerID" runat="server"
                        CssClass="form-control"></asp:Label>
                </div>

                <div class="form-group">
                    <label>Officer Name</label>
                    <asp:TextBox ID="txtOfficerName" runat="server"
                        CssClass="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>NIC Number</label>
                    <asp:TextBox ID="txtOfficerNIC" runat="server"
                        CssClass="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Phone Number</label>
                    <asp:TextBox ID="txtOfficerPhone" runat="server"
                        CssClass="form-control"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>New Password (optional)</label>
                    <asp:TextBox ID="txtOfficerPassword" runat="server"
                        TextMode="Password"
                        CssClass="form-control"></asp:TextBox>
                </div>

                <asp:Button ID="btnUpdateOfficer" runat="server"
                    Text="Update Profile"
                    CssClass="register-btn"
                    OnClick="btnUpdateOfficer_Click" />

                <asp:Label ID="lblOfficerMessage" runat="server"
                    CssClass="message"></asp:Label>

            </div>

        </div>

    </form>
</body>
</html>