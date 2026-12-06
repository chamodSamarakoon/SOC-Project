<%@ Page Language="C#" AutoEventWireup="true"  Async="true" CodeBehind="Profile.aspx.cs" Inherits="AgriConnect.WebForms.Profile" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect - My Profile</title>

    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 30px 15px;
        }

        .profile-container {
            width: 500px;
            max-width: 100%;
            margin: 30px auto;
            padding: 30px;
            background-color: white;
            border-radius: 14px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.10);
            box-sizing: border-box;
        }

        .profile-header {
            text-align: center;
            margin-bottom: 25px;
        }

        .profile-icon {
            width: 85px;
            height: 85px;
            line-height: 85px;
            margin: auto;
            border-radius: 50%;
            background-color: #e2f0e4;
            color: #174d32;
            font-size: 38px;
        }

        h1 {
            color: #174d32;
            font-size: 29px;
            margin-bottom: 8px;
        }

        h2 {
            color: #66856d;
            font-size: 17px;
            font-weight: normal;
            margin-top: 0;
        }

        .form-group {
            margin-bottom: 17px;
        }

        .form-group label {
            display: block;
            color: #174d32;
            font-weight: bold;
            margin-bottom: 7px;
        }

        .form-control {
            width: 100%;
            padding: 12px;
            border: 1px solid #cbd8cc;
            border-radius: 6px;
            font-size: 14px;
            box-sizing: border-box;
        }

        .form-control:focus {
            outline: none;
            border-color: #174d32;
            box-shadow: 0 0 5px rgba(23,77,50,0.2);
        }

        .readonly-field {
            background-color: #edf2ed;
        }

        .update-btn {
            width: 100%;
            padding: 13px;
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 7px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
        }

        .update-btn:hover {
            background-color: #286443;
        }

        .message {
            display: block;
            text-align: center;
            margin: 12px 0;
            font-weight: bold;
        }

        .note {
            color: #66856d;
            font-size: 12px;
            margin-top: 5px;
        }
        .back-btn {
    width: 100%;
    padding: 11px;
    background-color: #eaf5ee;
    color: #174d32;
    border: 1.5px solid #174d32;
    border-radius: 6px;
    font-size: 15px;
    font-weight: bold;
    cursor: pointer;
    margin-top: 10px;
}

.back-btn:hover {
    background-color: #174d32;
    color: #ffffff;
}
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="profile-container">

            <div class="profile-header">
                <div class="profile-icon">👤</div>
                <h1>AgriConnect</h1>
                <h2>My Profile</h2>
            </div>

            <div class="form-group">
                <label>User Role</label>
                <asp:TextBox ID="txtRole" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true">
                </asp:TextBox>
            </div>

            <div class="form-group">
                <label>User ID</label>
                <asp:TextBox ID="txtID" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true">
                </asp:TextBox>
            </div>

            <div class="form-group">
                <label>NIC Number</label>
                <asp:TextBox ID="txtNIC" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true">
                </asp:TextBox>
            </div>

            <div class="form-group">
                <label>Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server"
                    CssClass="form-control"
                    placeholder="Enter your full name">
                </asp:TextBox>
            </div>

            <div class="form-group">
                <label>Phone Number</label>
                <asp:TextBox ID="txtPhoneNo" runat="server"
                    CssClass="form-control"
                    TextMode="Phone"
                    placeholder="Enter your phone number">
                </asp:TextBox>
            </div>

            <asp:Panel ID="pnlCategory" runat="server"
                Visible="false">
                <div class="form-group">
                    <label>Supplier Category</label>
                    <asp:TextBox ID="txtCategory" runat="server"
                        CssClass="form-control"
                        placeholder="Enter your category">
                    </asp:TextBox>
                </div>
            </asp:Panel>

            <div class="form-group">
                <label>New Password</label>
                <asp:TextBox ID="txtNewPassword" runat="server"
                    CssClass="form-control"
                    TextMode="Password"
                    placeholder="Enter new password">
                </asp:TextBox>

                <div class="note">
                    Leave blank if you do not want to change your password.
                </div>
            </div>

            <div class="form-group">
                <label>Confirm New Password</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server"
                    CssClass="form-control"
                    TextMode="Password"
                    placeholder="Confirm new password">
                </asp:TextBox>
            </div>

            <asp:Label ID="lblProfileMessage" runat="server"
                CssClass="message">
            </asp:Label>

            <asp:Button ID="btnUpdate" runat="server"
                Text="Update Profile"
                CssClass="update-btn"
                OnClick="btnUpdate_Click" />

            <asp:Button ID="btnBackToDashboard" runat="server"
     Text="← Back to Dashboard"
    CssClass="back-btn"
    CausesValidation="false"
    OnClick="btnBackToDashboard_Click" />

        </div>

    </form>
</body>
</html>