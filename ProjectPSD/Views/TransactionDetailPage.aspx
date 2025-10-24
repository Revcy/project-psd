<%@ Page Title="Transaction Detail" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="TransactionDetailPage.aspx.cs" Inherits="ProjectPSD.Views.TransactionDetailPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Transaction Details</h1>

    <b>Transaction ID:</b> <asp:Label ID="lblTransactionID" runat="server" /><br /><br />

    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="False">
        <Columns>
            <asp:BoundField DataField="JewelName" HeaderText="Jewel Name" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
        </Columns>
    </asp:GridView>

    <br />
    <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" />
</asp:Content>
