<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="UpdateProfile.aspx.cs" Inherits="ProjectPSD.Views.UpdateProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>My Profile</h1>

    <div>
        <b>Username:</b> <asp:Label ID="lblUsername" runat="server" /><br />
        <b>Email:</b> <asp:Label ID="lblEmail" runat="server" /><br />
        <b>Gender:</b> <asp:Label ID="lblGender" runat="server" /><br />
        <b>Date of Birth:</b> <asp:Label ID="lblDOB" runat="server" /><br /><br />

        <h3>Change Password</h3>
        <asp:Label ID="lblOldPassword" runat="server" Text="Old Password:" /><br />
        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" /><br /><br />

        <asp:Label ID="lblNewPassword" runat="server" Text="New Password:" /><br />
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" /><br /><br />

        <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password:" /><br />
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" /><br /><br />

        <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click" /><br /><br />
        <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" />
    </div>
</asp:Content>
