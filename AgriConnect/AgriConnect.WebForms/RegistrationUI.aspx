<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistrationUI.aspx.cs" Inherits="AgriConnect.WebForms.Rejistation_UI" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect Registration</title>
    <style>
        body{
            background-color:#f4f1e8;
            font-family:Arial;
            margin:0;
            padding:20px;
        }
        .register-container{
            width:450px;
            margin:50px auto;
            padding:30px;
            background-color:white;
            border-radius:12px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
        }
        h1{
            color:#174d32;
            text-align:center;
            font-size:32px;
            font-weight:bold;
            margin-bottom:10px;
        }
        h2{
            color:#66856d;
            text-align:center;
            font-size:20px;
            margin-top:5px;
        }
        .form-gruop{
            margin-bottom:18px;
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

      .form-control:focus {
           border-color: #174d32;
           outline: none;
           box-shadow: 0 0 5px rgba(23,77,50,0.3);
      }
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <h1>AgriConnect</h1>
            <h2>Create Your Account</h2>

            <div class="form-group">
                <label>Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server"
                    CssClass="form-control"
                    placeholder="Enter your full name" OnTextChanged="txtFullName_TextChanged">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="rfvFullName"
                    runat="server"
                    ControlToValidate="txtFullName"
                    ErrorMessage="Please enter your full name"
                    ForeColor="Red"
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
        </div>

       <div class="form-group">
                <label>NIC</label>
                <asp:TextBox ID="txtNIC" runat="server"
                    CssClass="form-control"
                    placeholder="Enter your NIC">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="rfvNIC"
                    runat="server"
                    ControlToValidate="txtNIC"
                    ErrorMessage="Please enter your NIC"
                    ForeColor="Red"
                    Display="Dynamic">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="revNIC"
                    runat="server"
                    ControlToValidate="txtNIC"
                    ValidationExpression="^[0-9]{9}[vVxX]$"
                    ErrorMessage="Enter a valid NIC (e.g., 123456789V)"
                    ForeColor="Red"
                    Display="Dynamic">
                </asp:RegularExpressionValidator>
            </div>

        <div class="form-group">
            <label>Phone Number</label>
            <asp:TextBox ID="txtPhone" runat="server"
                CssClass="form-control"
                placeholder="Enter your phone number">
            </asp:TextBox>

         <asp:RequiredFieldValidator
            ID="rfvPhone"
            runat="server"
            ControlToValidate="txtPhone"
            ErrorMessage="Please enter your phone number"
            ForeColor="Red"
            Display="Dynamic">
        </asp:RequiredFieldValidator>

        <asp:RegularExpressionValidator
            ID="revPhone"
            runat="server"
            ControlToValidate="txtPhone"
            ValidationExpression="^[0-9]{10}$"
            ErrorMessage="Enter a valid 10-digit phone number"
            ForeColor="Red"
            Display="Dynamic">
        </asp:RegularExpressionValidator>
        </div>

        <div class="form-group">
            <label>User Role</label>
            <asp:DropDownList ID="ddlUserRole" runat="server"
                CssClass="form-control">
                <asp:ListItem Value="">Select Your Role</asp:ListItem>
                <asp:ListItem>Farmer</asp:ListItem>
                <asp:ListItem>Supplier</asp:ListItem>
                <asp:ListItem>Officer</asp:ListItem>
            </asp:DropDownList>

            <asp:RequiredFieldValidator
            ID="rfvUserRole"
            runat="server"
            ControlToValidate="ddlUserRole"
            InitialValue=""
            ErrorMessage="Please select your user role"
            ForeColor="Red"
            Display="Dynamic">
        </asp:RequiredFieldValidator>

            <div class="form-group">
            <label>Password</label>
            <asp:TextBox ID="txtPassword" runat="server"
                TextMode="Password"
                CssClass="form-control"
                placeholder="Enter your password">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="rfvPassword"
                runat="server"
                ControlToValidate="txtPassword"
                ErrorMessage="Please enter a password"
                ForeColor="Red"
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>

            <div class="form-group">
                <label>Confirm Password</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="Confirm your password">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                ID="rfvConfirmPassword"
                runat="server"
                ControlToValidate="txtConfirmPassword"
                ErrorMessage="Please confirm your password"
                ForeColor="Red"
                Display="Dynamic">
            </asp:RequiredFieldValidator>

            <asp:CompareValidator
                ID="cvPassword"
                runat="server"
                ControlToValidate="txtConfirmPassword"
                ControlToCompare="txtPassword"
                ErrorMessage="Passwords do not match"
                ForeColor="Red"
                Display="Dynamic">
            </asp:CompareValidator>

                <asp:Button ID="btnRegister" runat="server"
                Text="Register"
                CssClass="register-btn" 
                CausesValidation="true"
                OnClick="btnRegister_Click" />


                <p style="text-align:center; margin-top:20px;">
                    Already have an account?
                    <a href="Login.aspx">Login Here</a>
                </p>
            </div>
        </div>
        </div>
    </form>
</body>
</html>