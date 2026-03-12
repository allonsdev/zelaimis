<%@ Page Title="Country Project Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CountryProjectDetails.aspx.vb" Inherits="WebSysME.CountryProjectDetails" MaintainScrollPositionOnPostback="true" %>
<%@ Register Src="~/Controls/CountryLevelProjectDetailsControl.ascx" TagName="CountryLevelProjectDetailsControl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <uc1:CountryLevelProjectDetailsControl ID="ucCountryLevelProjectControl" runat="server"  />
    
</asp:Content>

