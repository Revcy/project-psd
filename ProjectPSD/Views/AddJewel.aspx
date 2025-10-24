<%@ Page Title="Add Jewel" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="AddJewel.aspx.cs" Inherits="ProjectPSD.Views.AddJewelPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Add New Jewel</h1>

    <div>
        <asp:Label ID="lblName" runat="server" Text="Jewel Name:"></asp:Label><br />
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />
        <br />

        <asp:Label ID="lblCategory" runat="server" Text="Category:"></asp:Label><br />
        <asp:DropDownList ID="ddlCategory" runat="server"></asp:DropDownList><br />
        <br />

        <asp:Label ID="lblBrand" runat="server" Text="Brand:"></asp:Label><br />
        <asp:DropDownList ID="ddlBrand" runat="server"></asp:DropDownList><br />
        <br />

        <asp:Label ID="lblPrice" runat="server" Text="Price ($):"></asp:Label><br />
        <asp:TextBox ID="txtPrice" runat="server" TextMode="Number"></asp:TextBox><br />
        <br />

        <asp:Label ID="lblYear" runat="server" Text="Release Year:"></asp:Label><br />
        <asp:TextBox ID="txtYear" runat="server" TextMode="Number"></asp:TextBox><br />
        <br />

        <asp:Button ID="btnAdd" runat="server" Text="Add Jewel" OnClick="btnAdd_Click" />
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" /><br />
        <br />

        <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" Text=" "></asp:Label>
    </div>
</asp:Content>
