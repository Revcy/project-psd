<%@ Page Title="Home" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="ProjectPSD.Views.HomePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Welcome to JAwels & Diamonds</h2>
    <asp:GridView ID="gvHome" runat="server" AutoGenerateColumns="False" OnRowCommand="gvHome_RowCommand">
        <Columns>
            <asp:BoundField DataField="JewelID" HeaderText="ID" />
            <asp:BoundField DataField="JewelName" HeaderText="Name" />
            <asp:BoundField DataField="JewelPrice" HeaderText="Price" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button Text="Detail" CommandName="detail" CommandArgument='<%# Eval("JewelID") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <br />
</asp:Content>
