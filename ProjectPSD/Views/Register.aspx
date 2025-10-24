<%@ Page Title="Register" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ProjectPSD.Views.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Register</h1>

    <div>
        <asp:Label ID="lblUsername" runat="server" Text="Username:"></asp:Label><br />
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox><br />

        <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label><br />
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email"></asp:TextBox><br />

        <asp:Label ID="lblPassword" runat="server" Text="Password:"></asp:Label><br />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox><br />

        <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password:"></asp:Label><br />
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox><br />

        <asp:Label ID="lblGender" runat="server" Text="Gender:"></asp:Label><br />
        <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
            <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
        </asp:RadioButtonList><br />

        <asp:Label ID="lblDOB" runat="server" Text="Date of Birth:"></asp:Label><br />
        <asp:TextBox ID="txtDOB" runat="server" TextMode="Date"></asp:TextBox><br />

        <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" /><br /><br />

        <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" ></asp:Label><br />

    </div>
</asp:Content>
