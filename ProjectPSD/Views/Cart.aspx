<%@ Page Title="Cart" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ProjectPSD.Views.CartPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>My Cart</h1>

    <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="False" OnRowCommand="gvCart_RowCommand">
        <Columns>
            <asp:BoundField DataField="JewelID" HeaderText="Jewel ID" />
            <asp:BoundField DataField="JewelName" HeaderText="Name" />
            <asp:BoundField DataField="BrandName" HeaderText="Brand" />
            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
            <asp:TemplateField HeaderText="Quantity">
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Quantity") %>' Width="40px" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="btnUpdate" runat="server" CommandName="UpdateItem" Text="Update" CommandArgument='<%# Eval("JewelID") %>' />
                    <asp:Button ID="btnRemove" runat="server" CommandName="RemoveItem" Text="Remove" CommandArgument='<%# Eval("JewelID") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />
    <b>Total: </b>
    <asp:Label ID="lblTotal" runat="server" Text="$0.00" /><br />
    <br />

    Payment Method:
    <asp:DropDownList ID="ddlPaymentMethod" runat="server">
        <asp:ListItem Text="-- Select --" Value="" />
        <asp:ListItem Text="Credit Card" Value="Credit Card" />
        <asp:ListItem Text="PayPal" Value="PayPal" />
        <asp:ListItem Text="Bank Transfer" Value="Bank Transfer" />
    </asp:DropDownList><br />
    <br />

    <asp:Button ID="btnClear" runat="server" Text="Clear Cart" OnClick="btnClear_Click" />
    <asp:Button ID="btnCheckout" runat="server" Text="Checkout" OnClick="btnCheckout_Click" /><br />
    <br />

    <asp:Label ID="ErrorLbl" runat="server" ForeColor="Red" Text=" "/>
</asp:Content>
