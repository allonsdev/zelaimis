<%@ Page Title="TestPage" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="TestPage.aspx.vb" Inherits="WebSysME.TestPage" %>
<%@ Register Src="~/Controls/ProjectObjectsMapping.ascx" TagPrefix="uc1" TagName="ucProjectObjectsMapping" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:ucProjectObjectsMapping runat="server" ID="ucProjectObjectsMapping" />
</asp:Content>
