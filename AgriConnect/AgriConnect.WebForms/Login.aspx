<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AgriConnect.WebForms.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect Login</title>
    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }
        .login-container {
            width: 450px;
            max-width: 90%;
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
            margin-bottom: 25px;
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
            margin-top: 5px;
        }
        .register-btn:hover {
            background-color: #66856d;
        }
        .buyer-btn {
            width: 100%;
            padding: 12px;
            background-color: #eaf5ee;
            color: #174d32;
            border: 1.5px solid #174d32;
            border-radius: 6px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
            margin-top: 10px;
        }
        .buyer-btn:hover {
            background-color: #174d32;
            color: white;
        }
        .error-message {
            color: red;
            font-size: 12px;
        }
        .message {
            display: block;
            margin-top: 12px;
            margin-bottom: 10px;
            text-align: center;
            font-weight: bold;
            color: red;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h1>AgriConnect</h1>
            <h2>Login to Your Account</h2>

            <!-- NIC -->
            <div class="form-group">
                <label>NIC</label>
                <asp:TextBox ID="txtLoginNIC" runat="server"
                    CssClass="form-control"
                    placeholder="Enter your NIC" />

                <asp:RequiredFieldValidator ID="rfvLoginNIC" runat="server"
                    ControlToValidate="txtLoginNIC"
                    ErrorMessage="Please enter your NIC"
                    CssClass="error-message"
                    Display="Dynamic"
                    ValidationGroup="LoginGroup" />

                <asp:RegularExpressionValidator ID="revLoginNIC" runat="server"
                    ControlToValidate="txtLoginNIC"
                    ValidationExpression="^([0-9]{9}[vVxX]|[0-9]{12})$"
                    ErrorMessage="Please enter a valid NIC"
                    CssClass="error-message"
                    Display="Dynamic"
                    ValidationGroup="LoginGroup" />
            </div>

            <!-- User Role -->
            <div class="form-group">
                <label>User Role</label>
                <asp:DropDownList ID="ddlUserRole" runat="server" CssClass="form-control">
                    <asp:ListItem Value="">Select Your Role</asp:ListItem>
                    <asp:ListItem Value="Farmer">Farmer</asp:ListItem>
                    <asp:ListItem Value="Supplier">Supplier</asp:ListItem>
                    <asp:ListItem Value="Officer">Officer</asp:ListItem>
                    <asp:ListItem Value="Admin">Admin</asp:ListItem>
                </asp:DropDownList>

                <asp:RequiredFieldValidator ID="rfvUserRole" runat="server"
                    ControlToValidate="ddlUserRole"
                    InitialValue=""
                    ErrorMessage="Please select your user role"
                    CssClass="error-message"
                    Display="Dynamic"
                    ValidationGroup="LoginGroup" />
            </div>

            <!-- Password -->
            <div class="form-group">
                <label>Password</label>
                <asp:TextBox ID="txtLoginPassword" runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="Enter your password" />

                <asp:RequiredFieldValidator ID="rfvLoginPassword" runat="server"
                    ControlToValidate="txtLoginPassword"
                    ErrorMessage="Please enter your password"
                    CssClass="error-message"
                    Display="Dynamic"
                    ValidationGroup="LoginGroup" />
            </div>

            <asp:Label ID="lblLoginMessage" runat="server" CssClass="message" />

            <asp:Button ID="btnLogin" runat="server"
                Text="Login"
                CssClass="register-btn"
                CausesValidation="true"
                ValidationGroup="LoginGroup"
                OnClick="btnLogin_Click" />

            <asp:Button ID="btnLoginAsBuyer" runat="server"
                Text="Login as a Buyer"
                CssClass="buyer-btn"
                CausesValidation="false"
                OnClick="btnLoginAsBuyer_Click" />

            <div style="margin-top: 15px; text-align: center;">
                Don't have an account? <a href="RegistrationUI.aspx">Register here</a>
            </div>
        </div>
    </form>
</body>
</html>