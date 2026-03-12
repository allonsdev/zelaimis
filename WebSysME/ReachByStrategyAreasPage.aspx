<%@ Page Title="Reach By Strategy Areas" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReachByStrategyAreasPage.aspx.vb" Inherits="WebSysME.ReachByStrategyAreasPage" %>

<%@ Register Src="~/Controls/ReachByStrategyAreas.ascx" TagPrefix="uc1" TagName="ReachByStrategyAreas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:ReachByStrategyAreas runat="server" ID="ReachByStrategyAreas" />
</asp:Content>
