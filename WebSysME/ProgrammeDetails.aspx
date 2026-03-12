<%@ Page Title="" Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProgrammeDetails.aspx.vb" Inherits="WebSysME.ProgrammeDetails" %>
<%@ Register Src="~/Controls/ProgrammeDetailsControl.ascx" TagPrefix="uc1" TagName="ProgrammeDetailsControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc1:ProgrammeDetailsControl runat="server" ID="ProgrammeDetailsControl" />
</asp:Content>

