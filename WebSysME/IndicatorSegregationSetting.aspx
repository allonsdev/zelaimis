<%@ Page Title="Indicator Segregation Setting" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="IndicatorSegregationSetting.aspx.vb" Inherits="WebSysME.IndicatorSegregationSetting1" %>
<%@ Register Src="~/Controls/IndicatorSegregationSetting.ascx" TagPrefix="uc1" TagName="IndicatorSegregationSetting" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:IndicatorSegregationSetting runat="server" ID="IndicatorSegregationSetting" />
</asp:Content>
