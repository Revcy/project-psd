<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="cr" %>

<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Views/NavBar.Master" AutoEventWireup="true" CodeBehind="ReportPage.aspx.cs" Inherits="ProjectPSD.Views.ReportPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Transaction Reports</h2>

    <cr:CrystalReportViewer 
        ID="CrystalReportViewer1" 
        runat="server"
        AutoDataBind="true" 
        EnableDatabaseLogonPrompt="false" 
        EnableParameterPrompt="false"
        HasToggleGroupTreeButton="false"
        HasExportButton="true"
        HasPrintButton="true"
        ToolPanelView="None"
        Width="100%"
        Height="1000px" />
</asp:Content>
