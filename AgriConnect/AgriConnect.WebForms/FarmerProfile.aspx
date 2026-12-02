<%@ Page Language="C#" AutoEventWireup="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>AgriConnect - Farmer Profile</title>

    <style>

        body {
            background-color: #f4f1e8;
            font-family: Arial;
            margin: 0;
            padding: 20px;
        }

        .profile-container {
            max-width: 800px;
            margin: 30px auto;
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
        }

        h2 {
            color: #66856d;
            text-align: center;
            font-size: 21px;
        }

        h3 {
            color: #174d32;
            margin-top: 25px;
        }

        .photo-section {
            text-align: center;
            margin: 25px 0;
        }

        .profile-image {
            width: 130px;
            height: 130px;
            border-radius: 50%;
            border: 4px solid #66856d;
            object-fit: cover;
            background-color: #e5eee4;
        }

        .upload-btn {
            display: block;
            margin: 15px auto;
            color: #174d32;
            font-weight: bold;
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

        .save-btn {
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

        .back-btn {
            display: block;
            text-align: center;
            margin-top: 20px;
            padding: 12px;
            background-color: #66856d;
            color: white;
            text-decoration: none;
            border-radius: 6px;
            font-weight: bold;
        }

        hr {
            border: 0;
            border-top: 1px solid #dddddd;
            margin: 25px 0;
        }

    </style>

</head>

<body>

<form id="form1" runat="server">

    <div class="profile-container">

        <h1>AgriConnect</h1>

        <h2>Farmer Profile</h2>

        <!-- Profile Photo -->

        <div class="photo-section">

            <img src="https://placehold.co/130x130/e5eee4/174d32?text=Photo"
                class="profile-image"
                alt="Farmer Profile Photo" />

            <input type="file" class="upload-btn"
                accept="image/*" />

        </div>

        <hr />

        <!-- Personal Information -->

        <h3>Personal Information</h3>

        <div class="form-group">
            <label>Farmer ID</label>
            <input type="text" class="form-control"
                placeholder="Enter Farmer ID" />
        </div>

        <div class="form-group">
            <label>NIC Number</label>
            <input type="text" class="form-control"
                placeholder="Enter NIC Number" />
        </div>

        <div class="form-group">
            <label>Full Name</label>
            <input type="text" class="form-control"
                placeholder="Enter your full name" />
        </div>

        <div class="form-group">
            <label>Phone Number</label>
            <input type="text" class="form-control"
                placeholder="Enter phone number" />
        </div>

        <div class="form-group">
            <label>Address</label>
            <input type="text" class="form-control"
                placeholder="Enter your address" />
        </div>

        <hr />

        <!-- Farm Information -->

        <h3>Farm Information</h3>

        <div class="form-group">
            <label>Farm Name</label>
            <input type="text" class="form-control"
                placeholder="Enter your farm name" />
        </div>

        <div class="form-group">
            <label>Farm Location</label>
            <input type="text" class="form-control"
                placeholder="Enter farm location" />
        </div>

        <div class="form-group">
            <label>Main Crops</label>
            <input type="text" class="form-control"
                placeholder="e.g. Paddy, Vegetables, Fruits" />
        </div>

        <div class="form-group">
            <label>Farm Description</label>
            <textarea class="form-control"
                rows="4"
                placeholder="Tell us about your farm"></textarea>
        </div>

        <hr />

        <!-- Buttons -->

        <button type="button" class="save-btn">
            Save Profile
        </button>

        <a href="FarmerDashbord.aspx" class="back-btn">
            Back to Dashboard
        </a>

    </div>

</form>

</body>
</html>
