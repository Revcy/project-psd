<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="MyOrder.aspx.cs" Inherits="ProjectPSD.Views.MyOrdersPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>My Orders</h1>

    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="False" OnRowCommand="gvOrders_RowCommand">
        <Columns>
            <asp:BoundField DataField="TransactionID" HeaderText="Transaction ID" />
            <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
            <asp:BoundField DataField="TransactionStatus" HeaderText="Status" />

            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:Button ID="btnView" runat="server" Text="View Details" CommandName="View" CommandArgument='<%# Eval("TransactionID") %>' />
                    <asp:Button ID="btnConfirm" runat="server" Text="Confirm Package" CommandName="Confirm" CommandArgument='<%# Eval("TransactionID") %>' Visible='<%# Eval("TransactionStatus").ToString() == "Arrived" %>' />
                    <asp:Button ID="btnReject" runat="server" Text="Reject Package" CommandName="Reject" CommandArgument='<%# Eval("TransactionID") %>' Visible='<%# Eval("TransactionStatus").ToString() == "Arrived" %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />
    <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" />
</asp:Content>
