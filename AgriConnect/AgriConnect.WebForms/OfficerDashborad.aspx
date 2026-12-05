<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OfficerDashborad.aspx.cs" Inherits="AgriConnect.WebForms.OfficerDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AgriConnect Officer Dashboard</title>

    <style>
        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }

        .dashboard-container {
            max-width: 1000px;
            margin: 35px auto;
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
            border: 1px solid #cbd8cc;
            border-radius: 6px;
            font-size: 14px;
            box-sizing: border-box;
        }

        .readonly-field {
            background-color: #edf2ed;
            color: #174d32;
            font-weight: 500;
        }

        .register-btn {
            padding: 11px 20px;
            background-color: #174d32;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 14px;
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

        .table-wrapper {
            overflow-x: auto;
            margin-top: 15px;
        }

        .farmer-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 650px;
        }

        .farmer-table th {
            background-color: #174d32;
            color: white;
            padding: 12px;
            text-align: left;
        }

        .farmer-table td {
            padding: 12px;
            border: 1px solid #d6e7d5;
        }

        .farmer-table tr:nth-child(even) {
            background-color: #f0f7ef;
        }

        .farmer-table input {
            max-width: 150px;
            padding: 7px;
        }

        .section-box {
            margin-top: 25px;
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
        <div>
    <asp:Button ID="btnProfile" runat="server" Text="Profile" CssClass="register-btn"
        style="width: auto; padding: 8px 18px; background-color: #174d32; margin-right: 8px;"
        CausesValidation="false" OnClick="btnProfile_Click" />

    <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="register-btn"
        style="width: auto; padding: 8px 18px; background-color: #c0392b;"
        CausesValidation="false" OnClick="btnLogout_Click" />
</div

        <hr />

        <h3>Officer Profile Details</h3>

        <div class="profile-box">

            <div class="form-group">
                <label>Officer ID</label>
                <asp:TextBox ID="txtOfficerID" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Officer Name</label>
                <asp:TextBox ID="txtOfficerName" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Role</label>
                <asp:TextBox ID="txtOfficerRole" runat="server"
                    CssClass="form-control readonly-field"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <asp:Label ID="lblOfficerMessage" runat="server"
                CssClass="message"></asp:Label>

        </div>

        <div class="section-box">

            <h3>Farmer Management</h3>

            <p style="color:#66856d;">
                View and update farmer information.
            </p>

            <div class="table-wrapper">

                <asp:GridView ID="gvFarmers" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="FarmerID"
                    CssClass="farmer-table"
                    OnRowEditing="gvFarmers_RowEditing"
                    OnRowCancelingEdit="gvFarmers_RowCancelingEdit"
                    OnRowUpdating="gvFarmers_RowUpdating"
                    EmptyDataText="No farmer records found." OnSelectedIndexChanged="gvFarmers_SelectedIndexChanged">

                    <Columns>

                        <asp:BoundField
                            DataField="FarmerID"
                            HeaderText="Farmer ID"
                            ReadOnly="true" />

                        <asp:BoundField
                            DataField="FarmerNIC"
                            HeaderText="NIC"
                            ReadOnly="true" />

                        <asp:BoundField
                            DataField="Farmername"
                            HeaderText="Farmer Name" />

                        <asp:BoundField
                            DataField="FarmerPhoneNo"
                            HeaderText="Phone Number" />

                        <asp:CommandField
                            ShowEditButton="true"
                            EditText="Edit"
                            UpdateText="Save"
                            CancelText="Cancel" />

                    </Columns>

                </asp:GridView>

            </div>

            <asp:Label ID="lblFarmerMessage" runat="server"
                CssClass="message"></asp:Label>

        </div>

    </div>

</form>
</body>
</html>