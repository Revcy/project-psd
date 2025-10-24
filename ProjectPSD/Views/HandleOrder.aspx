<%@ Page Title="Handle Orders" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="HandleOrder.aspx.cs" Inherits="ProjectPSD.Views.HandleOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Handle Orders</h1>

    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="False" OnRowCommand="gvOrders_RowCommand">
        <Columns>
            <asp:BoundField DataField="TransactionID" HeaderText="Transaction ID" />
            <asp:BoundField DataField="UserID" HeaderText="User ID" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:Button ID="btnAction" runat="server"
                        Text='<%# Eval("Status").ToString() == "Payment Pending" ? "Confirm Payment" : Eval("Status").ToString() == "Shipment Pending" ? "Ship Package" : "" %>'
                        Visible='<%# Eval("Status").ToString() == "Payment Pending" || Eval("Status").ToString() == "Shipment Pending" %>'
                        CommandName="Action"
                        CommandArgument='<%# Eval("TransactionID") %>' />
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>
    <br />
    <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" Text=" "/>
</asp:Content>
