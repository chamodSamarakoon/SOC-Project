<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FarmerDashbord.aspx.cs" Inherits="AgriConnect.WebForms.FarmerDashbord" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>AgriConnect Farmer Dashboard</title>

    <style>

        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }

        .register-container {
            width: 800px;
            max-width: 95%;
            margin: 30px auto;
            padding: 30px;
            background-color: white;
            border-radius: 12px;
            border: 1px solid #e0e0d5;
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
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
            font-size: 23px;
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
        }

        .register-btn:hover {
            background-color: #66856d;
        }

        .profile-btn {
            background-color: #66856d;
            color: white;
            border: none;
            border-radius: 6px;
            padding: 10px 20px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
            margin-right: 10px;
        }

        .profile-btn:hover {
            background-color: #174d32;
        }

        .logout-btn {
            background-color: #c0392b;
            color: white;
            border: none;
            border-radius: 6px;
            padding: 10px 20px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
        }

        .top-buttons {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 10px;
        }

        hr {
            border: 0;
            border-top: 1px solid #dddddd;
            margin: 25px 0;
        }

        @media screen and (max-width: 600px) {
            .register-container {
                padding: 20px;
            }

            h1 {
                font-size: 25px;
            }

            .top-buttons {
                flex-wrap: wrap;
            }
        }

            .profile-btn {
               display: inline-block;
               background-color: #66856d;
               color: white;
               text-decoration: none;
               border-radius: 6px;
               padding: 10px 20px;
               font-size: 15px;
               font-weight: bold;
            }

    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="register-container">

            <!-- Dashboard Heading -->

            <h1>AgriConnect - Farmer Dashboard</h1>

            <h2>Welcome, 
                <asp:Label ID="lblFarmerEmail" runat="server"></asp:Label>
            </h2>

            <!-- Profile and Logout Buttons -->

            <div class="top-buttons">

                <a href="FarmerProfile.aspx" class="profile-btn">
                     My Profile
                 </a>

                <asp:Button ID="btnLogout" runat="server"
                    Text="Logout"
                    CssClass="logout-btn"
                    CausesValidation="false"
                    OnClick="btnLogout_Click" />

            </div>

            <hr />

            <!-- Create New Supply Request -->

            <h3>Create New Supply Request</h3>

            <div class="form-group">

                <label>Item / Crop Supply Needed</label>

                <asp:TextBox ID="txtItemName" runat="server"
                    CssClass="form-control"
                    placeholder="e.g., Organic Fertilizer, Paddy Seeds">
                </asp:TextBox>

            </div>

            <div class="form-group">

                <label>Quantity (kg / units)</label>

                <asp:TextBox ID="txtQuantity" runat="server"
                    CssClass="form-control"
                    placeholder="e.g., 50 kg">
                </asp:TextBox>

            </div>

            <div class="form-group">

                <label>Additional Notes</label>

                <asp:TextBox ID="txtNotes" runat="server"
                    CssClass="form-control"
                    placeholder="Delivery location or urgency">
                </asp:TextBox>

            </div>

            <asp:Label ID="lblRequestStatus" runat="server"
                ForeColor="Green">
            </asp:Label>

            <asp:Button ID="btnSubmitRequest" runat="server"
                Text="Submit Supply Request"
                CssClass="register-btn"
                OnClick="btnSubmitRequest_Click" />

            <hr />

            <!-- My Supply Requests -->

            <h3>My Supply Requests</h3>

            <asp:GridView ID="gvSupplyRequests" runat="server"
                AutoGenerateColumns="true"
                CssClass="form-control"
                EmptyDataText="No supply requests submitted yet.">
            </asp:GridView>

        </div>

    </form>

</body>
</html>