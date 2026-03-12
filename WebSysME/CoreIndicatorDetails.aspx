<%@ Page Title="Core Indicator Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CoreIndicatorDetails.aspx.vb" Inherits="WebSysME.CoreIndicatorsDetails" %>

<%@ Register Src="~/Controls/CoreIndicatorDetailsControl.ascx" TagPrefix="uc1" TagName="CoreIndicatorDetailsControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:CoreIndicatorDetailsControl runat="server" ID="CoreIndicatorDetailsControl" />
</asp:Content>
