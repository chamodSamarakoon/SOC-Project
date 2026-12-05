<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FarmerDashbord.aspx.cs" Inherits="AgriConnect.WebForms.FarmerDashbord" %>

<!DOCTYPE html>

<html xmlns="[http://www.w3.org/1999/xhtml](http://www.w3.org/1999/xhtml)">
<head runat="server">
    <title>AgriConnect FarmerDashbord</title>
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
  .form-group label1 {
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

</style>
</head>
<body>
  <form id="form1" runat="server">
       <div class="register-container" style="max-width: 800px; margin: 30px auto;">
           <div style="display: flex; justify-content: space-between; align-items: center;">
              <div>
                  <h1>AgriConnect - Farmer Dashboard\</h1>
                   <p>Welcome, <strong><asp:Label ID="lblFarmerEmail" runat="server"></asp:Label></strong></p>
             </div>
               <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="register-btn"
                 style="width: auto; padding: 8px 18px; background-color: #c0392b;"
                   CausesValidation="false" OnClick="btnLogout_Click" />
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

          <h3>Create New Supply Request\</h3>
           <div class="form-group">
               <label>Item / Crop Supply Needed</label>
              <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control"
                 placeholder="e.g., Organic Fertilizer, Paddy Seeds"></asp:TextBox>
           </div>

           <div class="form-group">
               <label>Quantity (kg / units)</label>
              <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control"
    placeholder="e.g., 50 kg"></asp:TextBox>
           </div>

          <div class="form-group">
               <label>Additional Notes</label>
            <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control"
                 placeholder="Delivery location or urgency"></asp:TextBox>
           </div>

          <asp:Label ID="lblRequestStatus" runat="server" ForeColor="Green"></asp:Label>

           <asp:Button ID="btnSubmitRequest" runat="server" Text="Submit Supply Request"       
    CssClass="register-btn" OnClick="btnSubmitRequest_Click" />
           <hr style="margin: 25px 0;" />
          <h3>My Supply Requests</h3>
           <asp:GridView ID="gvSupplyRequests" runat="server" AutoGenerateColumns="true"
               CssClass="form-control" EmptyDataText="No supply requests submitted yet.">
           </asp:GridView>
       </div>
   </form>
</body>
</html>