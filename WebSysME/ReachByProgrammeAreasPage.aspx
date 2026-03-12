<%@ Page Title="Reach By Programme Areas" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReachByProgrammeAreasPage.aspx.vb" Inherits="WebSysME.ReachByProgrammeAreasPage" %>

<%@ Register Src="~/Controls/ReachByProgrammeArea.ascx" TagPrefix="uc1" TagName="ReachByProgrammeArea" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:ReachByProgrammeArea runat="server" ID="ReachByProgrammeArea" />
</asp:Content>
