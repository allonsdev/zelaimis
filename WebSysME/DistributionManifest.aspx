<%@ Page Title="Distribution Manifest" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DistributionManifest.aspx.vb" Inherits="WebSysME.DistributionManifect" %>
<%@ Register Src="~/Controls/DistributionManifest.ascx" TagName="DistributionManifest" TagPrefix="uc1" %>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
     <uc1:DistributionManifest ID="ucDistributionManifest" runat="server"  />
</asp:Content>


