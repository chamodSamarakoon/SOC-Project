<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="RegistrationUI.aspx.cs" Inherits="AgriConnect.WebForms.Rejistation_UI" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect Registration</title>

    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }

        .register-container {
            width: 450px;
            max-width: 90%;
            margin: 40px auto;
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
        }

        .register-btn:hover {
            background-color: #66856d;
        }

        .error-message {
            color: red;
            font-size: 12px;
        }

        .message {
            display: block;
            margin-top: 15px;
            text-align: center;
            font-weight: bold;
        }

        .login-link {
            text-align: center;
            margin-top: 20px;
        }

        .login-link a {
            color: #174d32;
            font-weight: bold;
            text-decoration: none;
        }
    </style>
</head>

<body>

<form id="form1" runat="server">

    <div class="register-container">

        <h1>AgriConnect</h1>
        <h2>Create Your Account</h2>

        <!-- ID -->
        <div class="form-group">
            <label>ID</label>

            <asp:TextBox ID="txtID" runat="server"
                CssClass="form-control"
                TextMode="Number"
                placeholder="Enter your ID" />

            <asp:RequiredFieldValidator ID="rfvID" runat="server"
                ControlToValidate="txtID"
                ErrorMessage="Please enter your ID"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />

            <asp:RegularExpressionValidator ID="revID" runat="server"
                ControlToValidate="txtID"
                ValidationExpression="^[1-9][0-9]*$"
                ErrorMessage="Enter a valid ID"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- NIC -->
        <div class="form-group">
            <label>NIC</label>

            <asp:TextBox ID="txtNIC" runat="server"
                CssClass="form-control"
                placeholder="Enter your NIC" />

            <asp:RequiredFieldValidator ID="rfvNIC" runat="server"
                ControlToValidate="txtNIC"
                ErrorMessage="Please enter your NIC"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />

            <asp:RegularExpressionValidator ID="revNIC" runat="server"
                ControlToValidate="txtNIC"
                ValidationExpression="^([0-9]{9}[vVxX]|[0-9]{12})$"
                ErrorMessage="Enter a valid NIC"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Name -->
        <div class="form-group">
            <label>Name</label>

            <asp:TextBox ID="txtFullName" runat="server"
                CssClass="form-control"
                placeholder="Enter your name" />

            <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
                ControlToValidate="txtFullName"
                ErrorMessage="Please enter your name"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Phone Number -->
        <div class="form-group">
            <label>Phone Number</label>

            <asp:TextBox ID="txtPhoneNo" runat="server"
                CssClass="form-control"
                TextMode="Phone"
                placeholder="Enter your phone number" />

            <asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server"
                ControlToValidate="txtPhoneNo"
                ErrorMessage="Please enter your phone number"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />

            <asp:RegularExpressionValidator ID="revPhoneNo" runat="server"
                ControlToValidate="txtPhoneNo"
                ValidationExpression="^0[0-9]{9}$"
                ErrorMessage="Enter a valid 10-digit phone number"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Role -->
        <div class="form-group">
            <label>User Role</label>

            <asp:DropDownList ID="ddlUserRole" runat="server"
                CssClass="form-control">

                <asp:ListItem Value="">Select Your Role</asp:ListItem>
                <asp:ListItem Value="Farmer">Farmer</asp:ListItem>
                <asp:ListItem Value="Supplier">Supplier</asp:ListItem>
                <asp:ListItem Value="Officer">Officer</asp:ListItem>
                <asp:ListItem Value="Admin">Admin</asp:ListItem>

            </asp:DropDownList>

            <asp:RequiredFieldValidator ID="rfvUserRole" runat="server"
                ControlToValidate="ddlUserRole"
                InitialValue=""
                ErrorMessage="Please select your role"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Password -->
        <div class="form-group">
            <label>Password</label>

            <asp:TextBox ID="txtPassword" runat="server"
                TextMode="Password"
                CssClass="form-control"
                placeholder="Enter your password" />

            <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                ControlToValidate="txtPassword"
                ErrorMessage="Please enter a password"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Confirm Password -->
        <div class="form-group">
            <label>Confirm Password</label>

            <asp:TextBox ID="txtConfirmPassword" runat="server"
                TextMode="Password"
                CssClass="form-control"
                placeholder="Confirm your password" />

            <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server"
                ControlToValidate="txtConfirmPassword"
                ErrorMessage="Please confirm your password"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />

            <asp:CompareValidator ID="cvPassword" runat="server"
                ControlToValidate="txtConfirmPassword"
                ControlToCompare="txtPassword"
                ErrorMessage="Passwords do not match"
                CssClass="error-message"
                Display="Dynamic"
                ValidationGroup="RegisterGroup" />
        </div>

        <!-- Register Button -->
        <asp:Button ID="btnRegister" runat="server"
            Text="Register"
            CssClass="register-btn"
            CausesValidation="true"
            ValidationGroup="RegisterGroup"
            OnClick="btnRegister_Click" />

        <asp:Label ID="lblMessage" runat="server"
            CssClass="message" />

        <div class="login-link">
            Already have an account?
            <a href="Login.aspx">Login Here</a>
        </div>

    </div>

</form>

</body>
</html>