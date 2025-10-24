<%@ Page Title="Details" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="DetailsPage.aspx.cs" Inherits="ProjectPSD.Views.DetailsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Jewel Details</h2>

    <asp:DetailsView ID="dvJewel" runat="server" AutoGenerateRows="False">
        <Fields>
            <asp:BoundField DataField="JewelName" HeaderText="Name" />
            <asp:BoundField DataField="MsCategory.CategoryName" HeaderText="Category" />
            <asp:BoundField DataField="MsBrand.BrandName" HeaderText="Brand" />
            <asp:BoundField DataField="MsBrand.BrandCountry" HeaderText="Country of Origin" />
            <asp:BoundField DataField="MsBrand.BrandClass" HeaderText="Class" />
            <asp:BoundField DataField="JewelPrice" HeaderText="Price" />
            <asp:BoundField DataField="JewelReleaseYear" HeaderText="Release Year" />
        </Fields>
    </asp:DetailsView>

    <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" OnClick="btnAddToCart_Click" Visible="false" />
    <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" Visible="false" />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" Visible="false" /><br /><br />

    <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" />
</asp:Content>
