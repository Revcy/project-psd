<%@ Page Title="Login" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProjectPSD.Views.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Login</h1>

    <div>
        <asp:Label ID="lblUsername" runat="server" Text="Username:"></asp:Label><br />
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox><br /><br />

        <asp:Label ID="lblPassword" runat="server" Text="Password:"></asp:Label><br />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox><br /><br />

        <asp:CheckBox ID="chkRememberMe" runat="server" Text=" Remember Me" /><br /><br />

        <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" Text=" "></asp:Label><br />

        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" /><br /><br />
    </div>
</asp:Content>
